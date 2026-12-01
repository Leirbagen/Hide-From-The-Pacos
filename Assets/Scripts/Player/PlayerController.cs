using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rigidBody3D;
    [SerializeField] private ConfigurableJoint mainJoint;

    [Header("UI")]
    [SerializeField] private Slider barraCansancio;
    [SerializeField] private GameObject panelGameOver;

    [Header("Movimiento")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 5.5f;
    [SerializeField] private float aceleracion = 25f;
    [SerializeField] private float frenado = 12f;
    [SerializeField] private float velocidadGiro = 500f;

    [Header("Salto y Testeo")]
    [SerializeField] private bool saltoInfinito = false;
    [SerializeField] private float fuerzaSalto = 10f;
    [SerializeField] private float distanciaDeteccionSuelo = 0.65f;
    [SerializeField] private LayerMask capaSuelo = ~0;

    [Header("Ragdoll")]
    [SerializeField] private float standSpringForce = 100f;
    [SerializeField] private float crouchSpringForce = 5f;
    [SerializeField] private float standUpSmoothness = 4f;

    [Header("Tropiezo")]
    [SerializeField] private float maxRunTime = 3f;
    [SerializeField] private float tripDuration = 5f;

    private Vector2 moveInputVector;
    private bool isJumpButtonPressed;
    private bool isGrounded;
    private bool isRunning;
    private bool isCrouching;
    private bool isTripped;
    private bool isArrested;

    private float currentSpringForce;
    private float runTimer;
    private float tripTimer;
    private float tiempoDesdeUltimoSalto = 1f;
    private const float COOLDOWN_SALTO = 0.15f;

    private void Start()
    {
        currentSpringForce = standSpringForce;
    }

    private void Update()
    {
        if (isArrested || CinematicaIntroNivel.EnCinematica || TutorialManager.JugadorCongelado)
        {
            moveInputVector = Vector2.zero;
            isRunning = false;
            isCrouching = false;
            isJumpButtonPressed = false;
            return;
        }

        moveInputVector.x = Input.GetAxisRaw("Horizontal");
        moveInputVector.y = Input.GetAxisRaw("Vertical");
        moveInputVector = Vector2.ClampMagnitude(moveInputVector, 1f);

        if (Input.GetKeyDown(KeyCode.Space) && (TutorialManager.PuedeSaltar || saltoInfinito))
        {
            isJumpButtonPressed = true;
        }

        isRunning = Input.GetKey(KeyCode.LeftShift) && TutorialManager.PuedeCorrer;
        isCrouching = Input.GetKey(KeyCode.C) && TutorialManager.PuedeAgacharse;

        if (isTripped)
        {
            tripTimer -= Time.deltaTime;
            if (tripTimer <= 0f)
            {
                isTripped = false;
            }
        }
        else
        {
            if (isRunning && moveInputVector.magnitude > 0f)
            {
                runTimer += Time.deltaTime;
                if (runTimer >= maxRunTime)
                {
                    isTripped = true;
                    tripTimer = tripDuration;
                    runTimer = 0f;
                }
            }
            else
            {
                if (runTimer > 0f)
                {
                    runTimer -= Time.deltaTime;
                }
            }
        }

        if (barraCansancio != null)
        {
            if (isTripped)
            {
                barraCansancio.value = 1f - (tripTimer / tripDuration);
            }
            else
            {
                barraCansancio.value = 1f - (runTimer / maxRunTime);
            }
        }
    }

    private void FixedUpdate()
    {
        tiempoDesdeUltimoSalto += Time.fixedDeltaTime;
        bool isDown = isCrouching || isTripped || isArrested;

        // 1. Control del resorte del Ragdoll
        if (isDown)
        {
            currentSpringForce = Mathf.Lerp(currentSpringForce, crouchSpringForce, Time.fixedDeltaTime * 15f);
            mainJoint.angularXMotion = ConfigurableJointMotion.Free;
            mainJoint.angularZMotion = ConfigurableJointMotion.Free;
        }
        else
        {
            currentSpringForce = Mathf.Lerp(currentSpringForce, standSpringForce, Time.fixedDeltaTime * standUpSmoothness);

            if (currentSpringForce > standSpringForce * 0.8f)
            {
                mainJoint.angularXMotion = ConfigurableJointMotion.Locked;
                mainJoint.angularZMotion = ConfigurableJointMotion.Locked;
            }
        }

        JointDrive drive = mainJoint.slerpDrive;
        drive.positionSpring = currentSpringForce;
        mainJoint.slerpDrive = drive;

        // 2. Detección de suelo ignorando el propio ragdoll y gravedad extra en el aire
        isGrounded = VerificarSuelo();
        if (!isGrounded)
        {
            rigidBody3D.AddForce(Vector3.down * 10f);
        }

        // 3. Rotación hacia donde camina
        if (moveInputVector.magnitude > 0f && !isArrested)
        {
            Vector3 direccionMirada = new Vector3(moveInputVector.x, 0f, -moveInputVector.y);
            Quaternion rotacionMeta = Quaternion.LookRotation(direccionMirada);
            mainJoint.targetRotation = Quaternion.RotateTowards(mainJoint.targetRotation, rotacionMeta, Time.fixedDeltaTime * velocidadGiro);
        }

        // 4. Movimiento y frenado controlado
        float targetSpeed = walkSpeed;
        if (isDown)
        {
            targetSpeed = 1.5f;
        }
        else if (isRunning)
        {
            targetSpeed = runSpeed;
        }

        Vector3 velocidadActualPlana = new Vector3(rigidBody3D.linearVelocity.x, 0f, rigidBody3D.linearVelocity.z);
        Vector3 direccionInput = new Vector3(-moveInputVector.x, 0f, -moveInputVector.y);
        Vector3 velocidadDeseada = direccionInput * targetSpeed;

        if (isArrested || CinematicaIntroNivel.EnCinematica || TutorialManager.JugadorCongelado)
        {
            velocidadDeseada = Vector3.zero;
        }

        Vector3 diferenciaVelocidad = velocidadDeseada - velocidadActualPlana;

        float fuerzaAplicar = frenado;
        if (moveInputVector.magnitude > 0f && !isArrested)
        {
            fuerzaAplicar = aceleracion;
        }

        if (isDown)
        {
            fuerzaAplicar = fuerzaAplicar * 0.4f;
        }

        rigidBody3D.AddForce(diferenciaVelocidad * fuerzaAplicar, ForceMode.Acceleration);

        // 5. Salto normal o infinito para pruebas
        if (isJumpButtonPressed)
        {
            bool puedeSaltarNormal = isGrounded && !isDown && tiempoDesdeUltimoSalto >= COOLDOWN_SALTO;

            if (saltoInfinito || puedeSaltarNormal)
            {
                if (saltoInfinito)
                {
                    Vector3 vel = rigidBody3D.linearVelocity;
                    vel.y = 0f;
                    rigidBody3D.linearVelocity = vel;
                }

                rigidBody3D.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
                tiempoDesdeUltimoSalto = 0f;
                isGrounded = false;
            }

            isJumpButtonPressed = false;
        }
    }

    private bool VerificarSuelo()
    {
        RaycastHit[] impactos = Physics.RaycastAll(
            rigidBody3D.position,
            Vector3.down,
            distanciaDeteccionSuelo,
            capaSuelo,
            QueryTriggerInteraction.Ignore
        );

        for (int i = 0; i < impactos.Length; i++)
        {
            if (!impactos[i].collider.transform.IsChildOf(transform.root))
            {
                return true;
            }
        }

        return false;
    }

    public void ArrestarJugador()
    {
        if (isArrested)
        {
            return;
        }

        isArrested = true;
        isRunning = false;
        moveInputVector = Vector2.zero;

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}