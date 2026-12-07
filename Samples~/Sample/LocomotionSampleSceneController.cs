using Locomotion.Motors;
using UnityEngine;
using UnityEngine.Rendering;

namespace Locomotion.Samples.SampleScene
{
    /// <summary>
    /// Simple camera follower, pipeline-safe default material fixer, and live telemetry HUD
    /// for the Character Locomotion SampleScene.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(CharacterControllerMotor3D))]
    public sealed class LocomotionSampleSceneController : MonoBehaviour
    {
        [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 5f, -8f);
        [SerializeField] private float followSharpness = 8f;

        private CharacterControllerMotor3D _motor;
        private Camera _mainCamera;

        private void OnEnable()
        {
            ApplyActiveRenderPipelineDefaultMaterial();
        }

        private void Awake()
        {
            ApplyActiveRenderPipelineDefaultMaterial();
            if (!Application.isPlaying) return;
            _motor = GetComponent<CharacterControllerMotor3D>();
            _mainCamera = Camera.main;
        }

        private void LateUpdate()
        {
            if (!Application.isPlaying || _mainCamera == null) return;
            Vector3 desired = transform.position + cameraOffset;
            _mainCamera.transform.position = Vector3.Lerp(
                _mainCamera.transform.position,
                desired,
                1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            _mainCamera.transform.LookAt(transform.position + Vector3.up * 1.0f);
        }

        private void OnGUI()
        {
            if (!Application.isPlaying || _motor == null) return;
            var state = _motor.State;
            GUILayout.BeginArea(new Rect(16f, 16f, 340f, 145f), "Locomotion Sample Scene", GUI.skin.window);
            GUILayout.Label("Controls: WASD / Arrows to Move, Space to Jump");
            GUILayout.Space(4f);
            GUILayout.Label($"Grounded: {state.IsGrounded}");
            GUILayout.Label($"Velocity: ({state.Velocity.x:F2}, {state.Velocity.y:F2}, {state.Velocity.z:F2})");
            GUILayout.Label($"Position: ({transform.position.x:F2}, {transform.position.y:F2}, {transform.position.z:F2})");
            GUILayout.EndArea();
        }

        private static void ApplyActiveRenderPipelineDefaultMaterial()
        {
            var rp = GraphicsSettings.currentRenderPipeline ?? GraphicsSettings.defaultRenderPipeline;
            if (rp == null || rp.defaultMaterial == null) return;
            foreach (var renderer in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (renderer.sharedMaterial == null ||
                    renderer.sharedMaterial.name == "Default-Material" ||
                    renderer.sharedMaterial.shader == null ||
                    renderer.sharedMaterial.shader.name == "Hidden/InternalErrorShader")
                {
                    renderer.sharedMaterial = rp.defaultMaterial;
                }
            }
        }
    }
}
