using GameCore.Pattern;
using GameLogic.Message;
using UnityEngine;

namespace GameLogic.Management
{
    public class CameraManager : MonoSingleton<CameraManager>
    {
        #region Zoom Settings
        [Header("Zoom Settings")]
        [SerializeField] private float mMoveSpeed = 0.015f;
        [SerializeField] private float mZoomSpeed = 45f;
        [SerializeField] private float mMoveSmoothDampSpeed = 0.1f;
        [SerializeField] private float mZoomSmoothDampSpeed = 0.15f;
        [SerializeField] private float mMinZoom = 2.5f;
        [SerializeField] private float mMaxZoom = 5.5f;
        [SerializeField] private Rect mMapSize = new Rect(-15, -9.3f, 30, 18.6f);

        private Camera mMainCamera;
        private bool mUpdateable;
        private Vector3 mTargetMove;
        private float mTargetZoom;
        private Vector3 cameraVelocity = Vector3.zero;
        private float sizeVelocity = 0f;
        private float mInitialZoom = 5.0f; // 기준값

        #endregion

        #region Initialization
        public void Initialize()
        {
            SetUpdateable(false);
            IsMainCameraSet();
        }
        public bool IsMainCameraSet()
        {
            if (mMainCamera == null)
            {
                mMainCamera = GameObject.FindAnyObjectByType<Camera>();
                if (mMainCamera != null)
                {
                    mTargetZoom = mMainCamera.orthographicSize;
                    mInitialZoom = mMainCamera.orthographicSize;
                    mTargetMove = mMainCamera.transform.position;
                }
            }
            return mMainCamera != null;
        }
        #endregion

        #region Update Handling (Move & Zoom)
        private void LateUpdate()
        {
            if (!IsMainCameraSet())
                return;

            // 카메라 이동 (스무딩)
            if ((mMainCamera.transform.position - mTargetMove).sqrMagnitude > 0.01f)
            {
                mMainCamera.transform.position = Vector3.SmoothDamp(
                    mMainCamera.transform.position, mTargetMove,
                    ref cameraVelocity, mMoveSmoothDampSpeed
                );
            }

            // 카메라 줌 (스무딩)
            if (Mathf.Abs(mMainCamera.orthographicSize - mTargetZoom) > 0.001f)
            {
                mMainCamera.orthographicSize = Mathf.SmoothDamp(
                    mMainCamera.orthographicSize, mTargetZoom,
                    ref sizeVelocity, mZoomSmoothDampSpeed
                );
                // LateUpdate에서는 Clamp 반복 호출 X!
            }
        }

        /// <summary>
        /// 드래그 이동: 줌 비율로 감도 보정
        /// </summary>
        public void HandleCameraMovement(Vector3 dragPos)
        {
            if (!IsMainCameraSet() || !mUpdateable)
                return;
            if (dragPos.sqrMagnitude <= 0.0001f)
                return;

            // 카메라 이동 감도는 현재 orthographicSize 기준!
            dragPos = dragPos * mMainCamera.orthographicSize * mMoveSpeed;

            SetCameraMovement(mMainCamera.transform.position + dragPos);
        }

        /// <summary>
        /// 줌 조절: Clamp는 목표값 변경 시 한 번만!
        /// </summary>
        public void HandleCameraZoom(float zoomDelta)
        {
            if (!IsMainCameraSet() || !mUpdateable)
                return;

            zoomDelta *= mZoomSpeed;

            if (Mathf.Abs(zoomDelta) > 0.001f)
            {
                float newTarget = Mathf.Clamp(mTargetZoom - zoomDelta, mMinZoom, mMaxZoom);

                if (!Mathf.Approximately(newTarget, mTargetZoom))
                {
                    mTargetZoom = newTarget;
                    // ★ 줌이 바뀌는 시점에만 Clamp(경계 보정)!
                    SetCameraMovement(mMainCamera.transform.position);
                }
            }
        }

        /// <summary>
        /// 목표 위치를 "목표 줌" 기준으로 Clamp (경계 밖이 보이지 않게!)
        /// </summary>
        private void SetCameraMovement(Vector3 movePos)
        {
            if (!IsMainCameraSet())
                return;

            float halfHeight = mTargetZoom;
            float halfWidth = halfHeight * mMainCamera.aspect;

            float minX = mMapSize.xMin + halfWidth;
            float maxX = mMapSize.xMax - halfWidth;
            float minY = mMapSize.yMin + halfHeight;
            float maxY = mMapSize.yMax - halfHeight;

            mTargetMove.x = Mathf.Clamp(movePos.x, minX, maxX);
            mTargetMove.y = Mathf.Clamp(movePos.y, minY, maxY);
            mTargetMove.z = mMainCamera.transform.position.z; // z 고정
        }

        /// <summary>
        /// 드래그 끝날 때 호출(velocity 즉시 0으로 리셋)
        /// </summary>
        public void OnEndDrag()
        {
            cameraVelocity = Vector3.zero;
        }
        #endregion

        #region Public Methods

        public Camera GetMainCamera()
        {
            if (IsMainCameraSet())
                return mMainCamera;
            return null;
        }

        public void SetUpdateable(bool able)
        {
            mUpdateable = able;
        }
        #endregion
    }
}
