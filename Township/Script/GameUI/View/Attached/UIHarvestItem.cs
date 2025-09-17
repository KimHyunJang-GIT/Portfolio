using GameLogic.Datas;
using GameLogic.Extension;
using GameLogic.Management;
using GameLogic.Types;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// [UIHarvestItem] : 수확 아이템 연출 (점프 후, 오른쪽 끝으로 포물선 이동 및 빨려들어가는 효과)
/// </summary>
public class UIHarvestItem : UIBase
{
    /// <summary>
    /// 수확 아이템 연출을 화면상의 특정 위치(앵커 기준)에서 시작
    /// </summary>
    public static void Show(int index, Vector3 startAnchoredPos)
    {
        UIHarvestItem mItem = UIManager.Instance.OpenModelessWindow<UIHarvestItem>("UI/Harvest", SortingLayerType.Attachment);
        ItemTable? itemTable = TableManager.Instance.GetNullableData<ItemTable>(index);

        if (mItem != null && itemTable.HasValue && CameraManager.Instance.GetMainCamera() != null)
        {
            Camera mMainCamera = CameraManager.Instance.GetMainCamera();

            // 인풋은 anchoredPosition(캔버스 로컬), 변환 필요
            Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(mMainCamera, startAnchoredPos);
            mItem.transform.position = screenPos;

            mItem.PlayHarvestEffect(itemTable.Value);
        }
        else
        {
            mItem?.Close();
        }
    }

    [Header("점프 연출 설정값")]
    public float mJumpPower = 55f;         // 한 번 점프의 Y 픽셀 이동량
    public float mJumpDuration = 0.15f;    // 한 번 점프 시간
    public int mMinJumpCount = 1;          // 최소 점프 횟수
    public int mMaxJumpCount = 3;          // 최대 점프 횟수

    [Header("포물선 이동 설정값")]
    public float mMinMoveDuration = 0.2f;  // 최소 이동 시간
    public float mMaxMoveDuration = 0.4f;  // 최대 이동 시간

    [Header("UI 참조")]
    [SerializeField] private RectTransform mRectTransform;
    [SerializeField] private Image mIcon;

    /// <summary>
    /// 점프와 포물선 이동 연출 시작
    /// </summary>
    public void PlayHarvestEffect(ItemTable itemTable)
    {
        mIcon.SetSprite(itemTable.iconImage);
        int mJumpCount = Random.Range(mMinJumpCount, mMaxJumpCount + 1);
        StartCoroutine(CoJumpAndFly(mJumpCount));
    }

    /// <summary>
    /// 점프 여러 번 후, 오른쪽으로 포물선 이동 및 흡수 효과
    /// </summary>
    private IEnumerator CoJumpAndFly(int mJumps)
    {
        for (int i = 0; i < mJumps; i++)
        {
            yield return StartCoroutine(CoJumpOnce());
        }
        yield return StartCoroutine(CoParabolaMoveAndAbsorb());
        Close();
    }

    /// <summary>
    /// 1회 점프 (상승→하강, position 기준)
    /// </summary>
    private IEnumerator CoJumpOnce()
    {
        Vector3 mOrigin = transform.position;
        Vector3 mPeak = mOrigin + Vector3.up * mJumpPower;
        float mHalfTime = mJumpDuration / 2f;
        float t = 0f;

        // 상승
        while (t < mHalfTime)
        {
            transform.position = Vector3.Lerp(mOrigin, mPeak, t / mHalfTime);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        t = 0f;
        // 하강
        while (t < mHalfTime)
        {
            transform.position = Vector3.Lerp(mPeak, mOrigin, t / mHalfTime);
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.position = mOrigin;
    }

    /// <summary>
    /// 오른쪽 끝(외곽)으로 2차 베지어(포물선) 이동 + 마지막 0.2초 흡수(스케일 축소) 연출
    /// </summary>
    private IEnumerator CoParabolaMoveAndAbsorb()
    {
        Vector3 mStart = transform.position;

        // 목적지 RectTransform 얻기 (ex: 인벤토리 아이콘)
        RectTransform targetRect = UIFullMenu.GetInvenRect(); // 이 메서드는 목적지 RectTransform을 반환해야 함
        if (targetRect == null)
            yield break;

        // 목적지 Canvas의 RenderMode에 따라 Camera 할당
        Camera targetCam = null;
        Canvas targetCanvas = targetRect.GetComponentInParent<Canvas>();
        if (targetCanvas != null &&
           (targetCanvas.renderMode == RenderMode.ScreenSpaceCamera || targetCanvas.renderMode == RenderMode.WorldSpace))
        {
            targetCam = targetCanvas.worldCamera;
        }
        // 목적지의 스크린좌표
        Vector3 mEnd = RectTransformUtility.WorldToScreenPoint(targetCam, targetRect.position);

        // 컨트롤 포인트는 중간 위쪽(더 큰 포물선 효과)
        Vector3 mControl = (mStart + mEnd) * 0.5f + Vector3.up * 250f;

        float mDuration = Random.Range(mMinMoveDuration, mMaxMoveDuration);
        float mTime = 0f;

        // 전체 이동 중, 마지막 0.2초간 Scale 같이 축소
        float scaleShrinkTime = 0.1f;
        float startScaleTime = Mathf.Max(0, mDuration - scaleShrinkTime);
        Vector3 originalScale = transform.localScale;

        while (mTime < mDuration)
        {
            float t = mTime / mDuration;
            // 2차 베지어 곡선
            Vector3 pos = Mathf.Pow(1 - t, 2) * mStart
                        + 2 * (1 - t) * t * mControl
                        + Mathf.Pow(t, 2) * mEnd;
            transform.position = pos;

            // 스케일 축소 연출 (마지막 0.2초 구간)
            if (mTime >= startScaleTime)
            {
                float shrinkT = (mTime - startScaleTime) / scaleShrinkTime;
                float scaleValue = Mathf.Lerp(1f, 0.6f, shrinkT);
                transform.localScale = originalScale * scaleValue;
            }
            else
            {
                transform.localScale = originalScale;
            }

            mTime += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.position = mEnd;
        transform.localScale = Vector3.zero;
    }
}
