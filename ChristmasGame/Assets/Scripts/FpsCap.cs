using UnityEngine;

[ExecuteInEditMode]
public class FpsCap : MonoBehaviour
{
    [SerializeField]
    private int targetFrameRate = 60;

    private void Awake()
    {
        #if UNITY_EDITOR
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFrameRate;
        #endif
    }
}