using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Vuforia;

public class ARModeManager : MonoBehaviour {
    [Header("AR Foundation (Cámara Frontal / Cara)")]
    public ARFaceManager faceManager;
    public ARCameraManager arCameraManager;

    [Header("Vuforia Engine (Cámara Trasera / Targets y Spiffo)")]
    public VuforiaBehaviour vuforiaBehaviour;

    [Header("Paneles de la Interfaz Canvas (Opcional)")]
    public GameObject panelUIEscaneo; // Botones del modo escáner / aula
    public GameObject panelUIFacial;  // Botones o controles del modo filtro facial

    void Start() {
        // Al arrancar la escena, iniciamos por defecto en modo escáner con la cámara trasera
        ActivarModoEscaneo();
    }

    /// <summary>
    /// Cambia la cámara a la frontal y activa el seguimiento de la cara con AR Foundation.
    /// </summary>
    public void ActivarModoFacial() {
        // 1. Apagamos Vuforia para liberar la cámara trasera
        if (vuforiaBehaviour != null) {
            vuforiaBehaviour.enabled = false;
        }

        // 2. Apagamos temporalmente el gestor de caras durante el cambio de cámara
        if (faceManager != null) {
            faceManager.enabled = false;
        }

        // 3. Solicitamos el cambio a la cámara frontal (Selfie)
        if (arCameraManager != null) {
            arCameraManager.requestedFacingDirection = CameraFacingDirection.User;
        }

        // 4. Reactivamos el gestor de caras
        if (faceManager != null) {
            faceManager.enabled = true;
        }

        // 5. Alternamos los paneles de la interfaz visual
        if (panelUIEscaneo != null) panelUIEscaneo.SetActive(false);
        if (panelUIFacial != null) panelUIFacial.SetActive(true);

        Debug.Log("Cambiado a Modo Facial (AR Foundation - Cámara User)");
    }

    /// <summary>
    /// Cambia la cámara a la trasera y activa Vuforia para detectar imágenes y a Spiffo.
    /// </summary>
    public void ActivarModoEscaneo() {
        // 1. Apagamos el gestor de caras de AR Foundation
        if (faceManager != null) {
            faceManager.enabled = false;
        }

        // 2. Solicitamos el cambio a la cámara trasera (World)
        if (arCameraManager != null) {
            arCameraManager.requestedFacingDirection = CameraFacingDirection.World;
        }

        // 3. Encendemos Vuforia Engine
        if (vuforiaBehaviour != null) {
            vuforiaBehaviour.enabled = true;
        }

        // 4. Alternamos los paneles de la interfaz visual
        if (panelUIEscaneo != null) panelUIEscaneo.SetActive(true);
        if (panelUIFacial != null) panelUIFacial.SetActive(false);

        Debug.Log("Cambiado a Modo Escáner (Vuforia - Cámara World)");
    }
}
