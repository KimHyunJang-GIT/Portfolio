using GameLogic.Datas;
using GameLogic.Define;
using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Message;
using UnityEngine;

/// <summary>
/// [GridEntityVisual]
/// - 엔티티(건물/설치물 등)의 외형/비주얼 제어 컴포넌트
/// - 메인 스프라이트, 선택/비선택 상태 효과, 정렬 순서, 인디케이터 등 UI 관련 책임 분리
/// </summary>
public class GridEntityVisual : MonoBehaviour
{
    protected GridEntity mGridEntity;

    // === [외형용 렌더러 및 오브젝트] ===
    [SerializeField] protected SpriteRenderer mMainSprite;
    [SerializeField] protected SpriteRenderer mShadow;
    [SerializeField] protected SpriteRenderer mPlacementIndicator;
    [SerializeField] protected SpriteRenderer mMoveIndicator;
    [SerializeField] protected SpriteRenderer mBlink;
    [SerializeField] protected PolygonCollider2D mCollider;
    [SerializeField] protected GameObject[] mBuildEditGroups;

    // 인디케이터(설치 가능/불가 등)용 스프라이트들
    protected Sprite[] mIndicatorSprites;

    /// <summary>
    /// 초기화: 엔티티 본체 연결 + 인디케이터 스프라이트 로드
    /// </summary>
    public void OnInit(GridEntity gridEntity)
    {
        mGridEntity = gridEntity;
        LoadIndicatorSprites();
    }

    /// <summary>
    /// 인디케이터용 스프라이트들 리소스에서 한 번만 로딩
    /// </summary>
    public void LoadIndicatorSprites()
    {
        mIndicatorSprites = Resources.LoadAll<Sprite>("tile_misc") as Sprite[];
    }

    /// <summary>
    /// 농장 본체 스프라이트 변경 (이름 기반)
    /// </summary>
    protected void SetFarmSprite(string spriteName)
    {
        mMainSprite.SetSprite(spriteName);
    }

    /// <summary>
    /// 선택/비선택 상태에 따라 비주얼 효과 갱신
    /// </summary>
    public virtual void OnSelectionChanged()
    {
        var manager = GridPlacementManager.Instance;
        if (mGridEntity.IsSelected())
        {
            switch (manager.mState)
            {
                case GridPlacementState.Build:
                case GridPlacementState.Edit:
                    UpdateVisualOnSelectedInEditOrBuildMode();
                    break;
                default:
                    UpdateVisualOnSelectedInDefultMode();
                    break;
            }
        }
        else
        {
            UpdateVisualOnDeselected();
        }
    }

    /// <summary>
    /// [Build/Edit] 선택 상태: UI 강조, 정렬 우선 순위↑
    /// </summary>
    protected void UpdateVisualOnSelectedInEditOrBuildMode()
    {
        mMainSprite.transform.localPosition = Vector3.up * 0.3f;
        mCollider.offset = Vector2.up * 0.3f;
        mBlink.SetActiveSelf(false);
        mBuildEditGroups.SetActiveSelf(true);
        UpdateSortingOrder(true);
    }

    /// <summary>
    /// [일반] 선택 상태: 심기/수확 등 모드에서 강조
    /// </summary>
    protected void UpdateVisualOnSelectedInDefultMode()
    {
        mMainSprite.transform.localPosition = Vector3.zero;
        mCollider.offset = Vector2.zero;
        mBlink.SetActiveSelf(true);
        mBuildEditGroups.SetActiveSelf(false);
        UpdateSortingOrder(false);
    }

    /// <summary>
    /// 비선택 상태: 모든 강조 비활성화
    /// </summary>
    protected void UpdateVisualOnDeselected()
    {
        mMainSprite.transform.localPosition = Vector3.zero;
        mCollider.offset = Vector2.zero;
        mBlink.SetActiveSelf(false);
        mBuildEditGroups.SetActiveSelf(false);
        UpdateSortingOrder(false);
    }

    public virtual void UpdateVisualIndicator(byte tempCellX, byte tempCellY)
    {
        bool canInstall = GridPlacementManager.Instance.GetGridInstallation(tempCellX, tempCellY);
        mPlacementIndicator.SetSprite(GetIndicatorSprite(canInstall ? "tile_misc_3" : "tile_misc_2"));
        UIManager.Instance.GetOrAddEvent<UIBuildStartButtonMessage>()?.Invoke(!canInstall);
    }

    // 인디케이터 이름으로 스프라이트 반환
    private Sprite GetIndicatorSprite(string spriteName)
    {
        if (mIndicatorSprites == null) return null;
        foreach (var sprite in mIndicatorSprites)
            if (sprite.name == spriteName)
                return sprite;
        return null;
    }

    /// <summary>
    /// 그리드 위치/선택 모드에 따라 드로우 콜 순서(소팅 오더) 변경
    /// </summary>
    public void UpdateSortingOrder(bool isBuildOrEditSelected)
    {
        var data = mGridEntity.GetData();
        if (data != null)
        {
            int width = GridPlacementManager.Instance.mGridWidth;
            int height = GridPlacementManager.Instance.mGridHeight;
            int total = width * height * 2;
            int sortVal = total - ((data.cellY * width + data.cellX) * 2);

            if (isBuildOrEditSelected)
            {
                mShadow.SortingOrder(total + 1);
                mMainSprite.SortingOrder(total + 2);
                mMoveIndicator.SortingOrder(total + 2);
                mPlacementIndicator.SortingOrder(total + 3);
            }
            else
            {
                mBlink.SortingOrder(sortVal - 1);
                mMainSprite.SortingOrder(sortVal);
            }
        }
    }
}
