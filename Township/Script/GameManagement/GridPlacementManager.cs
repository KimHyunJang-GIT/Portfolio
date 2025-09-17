using GameCore.Pattern;
using UnityEngine;
using UnityEngine.Events;

namespace GameLogic.Management
{
    using Define;
    using Message;

    /// <summary>
    /// 마름모 형태의 타일 그리드 셀 배치 및 마우스 위치에 따른 셀 선택 시각화 매니저
    /// </summary>
    public class GridPlacementManager : Singleton<GridPlacementManager>
    {
        [Header("Grid Settings")]
        public int mGridWidth = 14;
        public int mGridHeight = 9;

        public float mCellWidth = 1.7f;     // 마름모 한 셀의 가로 너비 (x 방향)
        public float mCellHeight = 1.0f;    // 마름모 한 셀의 세로 높이 (y 방향)

        private Vector3 mTempPos = new Vector3(-2, -5.5f, 0);
        private bool[][] GridInstallation;   // 셀 영역에 건물이 설치 되었는지 값

        public GridPlacementState mState { get; private set; }
        public GridEntity mSelect { get; private set; }
        public int mPlantingTable { get; private set; }
        public bool mHarvest;
        private GridPlacementMessage mMessage;

        public void Initialize()
        {
            SetGridEntity(null);
            mHarvest = false;
            mPlantingTable = -1;
            mState = GridPlacementState.Default;
            mMessage = new GridPlacementMessage();
            InitGridInstallation();
        }

        public void ChangeState(GridPlacementState state)
        {
            if (mState != state)
            {
                mState = state;
                GetOrAddEvent<GridPlacementStageChageMessage>()?.Invoke();
                SetGridEntity(null);
            }
        }

        public void SelectBuildingToMove()
        {
            if(mSelect != null)
                mSelect.PreviewTempMove();
        }

        public void SelectBuildingToMoveComplete()
        {
            if (mSelect != null)
                mSelect.ConfirmMove();
        }

        public void SetPlantingTable(int tableIndex)
        {
            mPlantingTable = tableIndex;
        }

        public void SetHarvest(bool isHarvest)
        {
            mHarvest = isHarvest;
        }

        public void SetGridEntity(GridEntity entity)
        {
            if (mSelect != entity)
            {
                GridEntity oreEntity = mSelect;
                mSelect = entity;

                // 현재 버전에 선택이 되었다고 알려주는거
                if (mSelect != null)
                    mSelect.OnSelectionChanged();
                // 이전에 있던거에 선택이 해제 되었다고 알려주는거
                if (oreEntity != null)
                    oreEntity.OnSelectionChanged();
            }
        }

        public GridEntity GetGridEntity()
        {
            return mSelect;
        }

        public GameObject SelectedGameobject()
        {
            if (mSelect != null)
                return mSelect.gameObject;

            return null;
        }

        public T GetOrAddEvent<T>() where T : UnityEventBase, new()
        {
            T events = mMessage.GetEvent<T>();
            if (events == null)
                events = mMessage.AddEvent<T>();

            return events;
        }

        private void InitGridInstallation()
        {
            // 그리드 초기화
            GridInstallation = new bool[mGridWidth][];

            // 각 행을 개별적으로 초기화
            for (int i = 0; i < mGridWidth; i++)
            {
                GridInstallation[i] = new bool[mGridHeight];
            }

            SetGridInstallation(6, 8, true);
            SetGridInstallation(7, 8, true);
            SetGridInstallation(12, 1, true);
        }

        public void SetGridInstallation(int cellx, int celly, bool Installation)
        {
            if(GridInstallation.Length > cellx)
            {
                if(GridInstallation[cellx].Length > celly)
                {
                    GridInstallation[cellx][celly] = Installation;
                }
            }
        }

        /// <summary>
        /// 사용중이면 True 사용중이 아니면 False
        /// </summary>
        /// <param name="cellx"></param>
        /// <param name="celly"></param>
        /// <param name="Installation"></param>
        /// <returns></returns>
        public bool GetGridInstallation(int cellx, int celly)
        {
            if (GridInstallation.Length > cellx)
            {
                if (GridInstallation[cellx].Length > celly)
                {
                    return GridInstallation[cellx][celly];
                }
            }

            return true;
        }

        public void CalculateMouseCell(byte cellX, byte cellY, UnityAction<Vector3, Vector2Int> callBack)
        {
            if (CameraManager.Instance.GetMainCamera() == null || Field.mTransform == null)
                return;

            Vector3 mouseWorld = GetMouseWorldPosition();

            for (int y = 0; y < mGridHeight; y++)
            {
                for (int x = 0; x < mGridWidth; x++)
                {
                    Vector3 center = GetCellCenter(x, y);

                    // 해당 셀의 꼭짓점 좌표 계산
                    Vector3[] corners = GetRhombusCorners(center);

                    // 마우스가 이 셀 안에 있다면
                    if (PointInRhombus(mouseWorld, corners))
                    {
                        // 선택된 셀이 변경된 경우에만 empty 위치 갱신
                        if (cellX != x || cellY != y)
                        {
                            callBack?.Invoke(center, new Vector2Int(x, y));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 셀 좌표 (x, y)에 해당하는 마름모 중심 위치 계산
        /// </summary>
        public Vector3 GetCellCenter(int x, int y)
        {
            float cx = (x - y) * mCellWidth * 0.5f;
            float cy = (x + y) * mCellHeight * 0.5f;
            Vector3 position = Field.mTransform != null ? Field.mTransform.position : Vector3.zero;
            return new Vector3(cx, cy, 0f) + position + mTempPos + Vector3.back;
        }

        /// <summary>
        /// 현재 마우스 위치를 월드 좌표로 변환합니다.
        /// </summary>
        private Vector3 GetMouseWorldPosition()
        {
            Vector3 screenMousePos = Input.mousePosition;
            screenMousePos.z = 0f; // 카메라에서의 거리 (Orthographic이라 0)
            return CameraManager.Instance.GetMainCamera().ScreenToWorldPoint(screenMousePos);
        }

        /// <summary>
        /// 주어진 점이 마름모 안에 포함되는지 검사합니다.
        /// </summary>
        private bool PointInRhombus(Vector3 point, Vector3[] corners)
        {
            // 마름모를 두 개의 삼각형으로 나눠 검사
            return IsPointInTriangle(point, corners[0], corners[1], corners[2]) ||
                   IsPointInTriangle(point, corners[0], corners[2], corners[3]);
        }

        /// <summary>
        /// 점이 삼각형 안에 있는지 확인 (Barycentric 방식)
        /// </summary>
        private bool IsPointInTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            float d1 = Sign(p, a, b);
            float d2 = Sign(p, b, c);
            float d3 = Sign(p, c, a);

            bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
            bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);

            return !(hasNeg && hasPos);
        }

        private float Sign(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            return (p1.x - p3.x) * (p2.y - p3.y) -
                   (p2.x - p3.x) * (p1.y - p3.y);
        }

        /// <summary>
        /// 마름모의 중심 좌표를 기준으로 꼭짓점 4개를 반환 (Top, Right, Bottom, Left 순)
        /// </summary>
        private Vector3[] GetRhombusCorners(Vector3 center)
        {
            return new Vector3[]
            {
                center + new Vector3(0f, mCellHeight * 0.5f, 0f),      // Top
                center + new Vector3(mCellWidth * 0.5f, 0f, 0f),       // Right
                center + new Vector3(0f, -mCellHeight * 0.5f, 0f),     // Bottom
                center + new Vector3(-mCellWidth * 0.5f, 0f, 0f)       // Left
            };
        }
    }
}
