using UnityEngine;

namespace QFramework.SpaceWar
{
    public class Billboard : MonoBehaviour
    {
        private Canvas mCanvas;
        private Transform mCamTransform;

        void Start()
        {
            mCanvas = GetComponent<Canvas>();
            // 自动寻找场景中的主相机
            if (Camera.main != null)
            {
                mCamTransform = Camera.main.transform;
                mCanvas.worldCamera = Camera.main;
            }
        }

        void LateUpdate()
        {
            if (mCamTransform != null)
            {
                // 让血条始终背对着相机（即文字正对相机）
                transform.LookAt(transform.position + mCamTransform.forward);
            }
        }
    }
}