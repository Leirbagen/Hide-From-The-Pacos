using UnityEngine;

public static class ProgresoJugador
{
    public const int XP_PARA_SUBIR_NIVEL = 100;

    public static int ObtenerDinero()
    {
        return PlayerPrefs.GetInt("DineroBs", 0);
    }

    public static void AgregarDinero(int cantidad)
    {
        int actual = ObtenerDinero();
        PlayerPrefs.SetInt("DineroBs", actual + cantidad);
        PlayerPrefs.Save();
    }

    public static bool GastarDinero(int cantidad)
    {
        int actual = ObtenerDinero();
        if (actual >= cantidad)
        {
            PlayerPrefs.SetInt("DineroBs", actual - cantidad);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    // --- NIVEL Y EXPERIENCIA ---
    public static int ObtenerNivel()
    {
        return PlayerPrefs.GetInt("NivelJugador", 1);
    }

    public static int ObtenerExperiencia()
    {
        return PlayerPrefs.GetInt("ExperienciaJugador", 0);
    }

    public static void AgregarExperiencia(int cantidadXP)
    {
        int xpActual = ObtenerExperiencia() + cantidadXP;
        int nivelActual = ObtenerNivel();

        while (xpActual >= XP_PARA_SUBIR_NIVEL)
        {
            xpActual -= XP_PARA_SUBIR_NIVEL;
            nivelActual++;
        }

        PlayerPrefs.SetInt("ExperienciaJugador", xpActual);
        PlayerPrefs.SetInt("NivelJugador", nivelActual);
        PlayerPrefs.Save();
    }

    // --- PROGRESO DEL TUTORIAL ---
    public static bool TutorialCompletado()
    {
        return PlayerPrefs.GetInt("TutorialCompletado", 0) == 1;
    }

    public static void CompletarTutorial()
    {
        PlayerPrefs.SetInt("TutorialCompletado", 1);
        PlayerPrefs.Save();
    }

    // --- AVISO FIN DE DEMO / NIVEL 1 ---
    public static void CompletarNivel1()
    {
        PlayerPrefs.SetInt("Nivel1Completado", 1);
        PlayerPrefs.Save();
    }

    public static bool DebeMostrarAvisoDemo()
    {
        bool nivel1Terminado = PlayerPrefs.GetInt("Nivel1Completado", 0) == 1;
        bool yaMostrado = PlayerPrefs.GetInt("AvisoDemoMostrado", 0) == 1;
        return nivel1Terminado && !yaMostrado;
    }

    public static void MarcarAvisoDemoMostrado()
    {
        PlayerPrefs.SetInt("AvisoDemoMostrado", 1);
        PlayerPrefs.Save();
    }

    // --- SKINS ---
    public static bool TieneSkin(int indiceSkin)
    {
        if (indiceSkin == 0)
        {
            return true;
        }

        int estado = PlayerPrefs.GetInt("SkinComprada_" + indiceSkin, 0);
        return estado == 1;
    }

    public static void DesbloquearSkin(int indiceSkin)
    {
        PlayerPrefs.SetInt("SkinComprada_" + indiceSkin, 1);
        PlayerPrefs.Save();
    }
}