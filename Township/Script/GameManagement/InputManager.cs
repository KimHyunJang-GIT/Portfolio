using GameCore.Pattern;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameLogic.Management
{
    using Message;
    using Extension;

    /// <summary>
    /// 게임 전역 입력 매니저
    /// - 롱프레스, 드래그, 클릭 등 통합 처리
    /// - 입력 대상에 메시지 방식으로 콜백 전달
    /// </summary>
    public class InputManager : MonoSingleton<InputManager>
    {
        #region Long Press Settings
        [Header("Long Press Settings")]
        public float mLongPressThreshold = 0.5f;    // 롱프레스 인식 시간 (초)
        public float mDragThreshold = 1f;           // 드래그 판정 거리 (월드 단위)
        #endregion

        #region Private Fields
        private GameObject mCurrentTarget;          // 현재 입력 대상
        private GameObject mDragOverTarget;         // 드래그 오버 대상
        private GameObject mDraggedObject;          // 드래그 중인 객체

        private Vector2 mPressPosition;             // 마우스/터치 누른 위치
        private Vector2 mDragPosition;              // 마지막 드래그 위치

        private float mPressTime;                   // 누른 시간
        private bool mIsDragging = false;           // 드래그 중 여부
        private bool mIsLongPressed = false;        // 롱프레스 상태(현재 롱프레스 중)
        private bool mLongPressTriggered = false;   // 롱프레스 “이미 1회 발생” 플래그

        private float mLastTouchDistance = 0f;      // 핀치(모바일) 거리 추적
        private const KeyCode EscapeKey = KeyCode.Escape;
        private Camera mCamera;
        #endregion

        #region Initialization
        public void Initialize()
        {
        }

        private bool GetCamera()
        {
            if(mCamera == null)
            {
                mCamera = CameraManager.Instance.GetMainCamera();
            }

            return mCamera != null;
        }
        #endregion

        #region Update Method
        protected void Update()
        {
            HandlePressAndDrag();
            HandleZoom();
        }
        #endregion

        #region Input Handling (Press & Drag)
        /// <summary>
        /// 마우스/터치 입력 상태 통합 처리
        /// </summary>
        private void HandlePressAndDrag()
        {
            if (!GetCamera())
                return;

#if UNITY_EDITOR || UNITY_STANDALONE
            Vector2 worldPos = mCamera.ScreenToWorldPointEX(Input.mousePosition);

            if (Input.GetMouseButtonDown(0))
                TryBeginPress(worldPos);
            if (Input.GetMouseButton(0))
                UpdatePressState(worldPos);
            if (Input.GetMouseButtonUp(0))
                EndPress(worldPos);
#else
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                Vector2 worldPos = mCamera.ScreenToWorldPointEX(touch.position);

                if (touch.phase == TouchPhase.Began)
                    TryBeginPress(worldPos);
                else if ((touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) )
                    UpdatePressState(worldPos);
                else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) )
                    EndPress(worldPos);
            }
#endif
        }
        #endregion

        #region Press Handling Methods

        /// <summary>
        /// 입력 시작 처리 (Raycast로 대상 탐색)
        /// </summary>
        private void TryBeginPress(Vector2 worldPos)
        {
            // UI 위 클릭은 무시
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
            if (hit.collider)
            {
                mCurrentTarget = hit.collider.gameObject;
                mPressPosition = worldPos;
                mPressTime = Time.time;
                mIsDragging = false;
                mIsLongPressed = false;
                mLongPressTriggered = false; // 롱프레스 “트리거”도 초기화

                mCurrentTarget.SendMessage("OnPress", true, SendMessageOptions.DontRequireReceiver);
            }
        }

        /// <summary>
        /// 입력 유지 중 상태 (롱프레스/드래그 등 판정 및 처리)
        /// </summary>
        private void UpdatePressState(Vector2 worldPos)
        {
            if (mCurrentTarget != null)
            {
                float heldTime = Time.time - mPressTime;
                float movedDistance = Vector2.Distance(mPressPosition, worldPos);

                // [롱프레스 시작] (단 1회만)
                if (!mIsDragging && !mLongPressTriggered && heldTime >= mLongPressThreshold)
                {
                    mCurrentTarget.SendMessage("OnLongPressStart", SendMessageOptions.DontRequireReceiver);
                    mIsLongPressed = true;
                    mLongPressTriggered = true;
                }

                // [드래그 시작]
                if (!mIsDragging && movedDistance >= mDragThreshold)
                {
                    // 롱프레스 중이었다면 롱프레스 종료
                    if (mIsLongPressed)
                    {
                        mCurrentTarget.SendMessage("OnLongPressEnd", SendMessageOptions.DontRequireReceiver);
                        mIsLongPressed = false;
                    }
                    mCurrentTarget.SendMessage("OnDragStart", SendMessageOptions.DontRequireReceiver);
                    mDraggedObject = mCurrentTarget;
                    mDragPosition = worldPos;
                    mIsDragging = true;
                }

                // [드래그 중]
                if (mIsDragging)
                {
                    mDraggedObject.SendMessage("OnDrag", (Vector2)Input.mousePosition, SendMessageOptions.DontRequireReceiver);

                    RaycastHit2D dragOver = Physics2D.Raycast(worldPos, Vector2.zero);
                    GameObject overTarget = dragOver.collider ? dragOver.collider.gameObject : null;

                    // [드래그 오버/아웃 판정]
                    if (overTarget != mDragOverTarget)
                    {
                        mDragOverTarget?.SendMessage("OnDragOut", mDraggedObject, SendMessageOptions.DontRequireReceiver);
                        overTarget?.SendMessage("OnDragOver", mDraggedObject, SendMessageOptions.DontRequireReceiver);
                        mDragOverTarget = overTarget;
                    }

                    // [카메라 이동] (드래그 중, 선택 객체가 아닐 때만)
                    if (Input.mousePositionDelta.sqrMagnitude > 0.01f &&
                        GridPlacementManager.Instance.SelectedGameobject() != mDraggedObject)
                    {
                        UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.Invoke();
                        CameraManager.Instance.HandleCameraMovement(-Input.mousePositionDelta);
                    }

                    mDragPosition = worldPos;
                }
            }
            else
            {
                // UI 위 클릭 무시
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return;

                RaycastHit2D dragOver = Physics2D.Raycast(worldPos, Vector2.zero);
                GameObject overTarget = dragOver.collider ? dragOver.collider.gameObject : null;

                // [드래그 오버 처리] (대상 변화 시에만)
                if (overTarget != mDragOverTarget)
                {
                    overTarget?.SendMessage("OnDragOver", overTarget, SendMessageOptions.DontRequireReceiver);
                    mDragOverTarget = overTarget;
                }
            }
        }

        /// <summary>
        /// 입력 종료 처리 (OnClick/OnDragEnd/OnLongPressEnd 등)
        /// </summary>
        private void EndPress(Vector2 worldPos)
        {
            if (mCurrentTarget)
            {
                mCurrentTarget.SendMessage("OnPress", false, SendMessageOptions.DontRequireReceiver);

                // [일반 클릭] (드래그/롱프레스가 아닌 경우만)
                if (!mIsDragging && !mIsLongPressed && !mLongPressTriggered)
                {
                    UIManager.Instance.GetOrAddEvent<UIFarmInfoCloseMessage>()?.Invoke();
                    mCurrentTarget.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
                }

                // [롱프레스 종료]
                if (mIsLongPressed || mLongPressTriggered)
                {
                    mCurrentTarget.SendMessage("OnLongPressEnd", SendMessageOptions.DontRequireReceiver);
                    mIsLongPressed = false;
                    mLongPressTriggered = false;
                }
            }

            // [드래그 종료]
            if (mIsDragging && mDraggedObject)
            {
                mDraggedObject.SendMessage("OnDragEnd", SendMessageOptions.DontRequireReceiver);
                CameraManager.Instance.OnEndDrag();
            }

            // 상태 초기화
            mCurrentTarget = null;
            mDraggedObject = null;
            mDragOverTarget = null;
            mIsDragging = false;
            mIsLongPressed = false;
            mLongPressTriggered = false;
        }
        #endregion

        #region Zoom Handling
        /// <summary>
        /// 마우스 휠/핀치 등 줌 인/아웃 처리
        /// </summary>
        private void HandleZoom()
        {
            float zoomDelta = 0f;
#if UNITY_EDITOR || UNITY_STANDALONE
            zoomDelta = Input.mouseScrollDelta.y * Time.deltaTime;
#else
            if (!GetCamera())
                return;

            if (Input.touchCount == 2)
            {
                Touch touch0 = Input.GetTouch(0);
                Touch touch1 = Input.GetTouch(1);
                Vector3 pos0 = mCamera.ScreenToWorldPointEX(touch0.position);
                Vector3 pos1 = mCamera.ScreenToWorldPointEX(touch1.position);
                float currentDistance = Vector2.Distance(pos0, pos1);

                if (touch0.phase == TouchPhase.Began || touch1.phase == TouchPhase.Began)
                {
                    mLastTouchDistance = currentDistance;
                }
                else
                {
                    float delta = mLastTouchDistance - currentDistance;
                    zoomDelta = -delta * 0.01f;
                    mLastTouchDistance = currentDistance;
                }
            }
#endif
            CameraManager.Instance.HandleCameraZoom(zoomDelta);
        }
        #endregion

        #region Escape Key Handling
        /// <summary>
        /// ESC 키 입력 체크 (예: 게임 UI 닫기)
        /// </summary>
        public void HandleEscapeKey()
        {
            if (Input.GetKeyDown(EscapeKey))
            {
                UIManager.Instance.GetOrAddEvent<UIEscapeMessage>().Invoke();
            }
        }
        #endregion
    }
}
