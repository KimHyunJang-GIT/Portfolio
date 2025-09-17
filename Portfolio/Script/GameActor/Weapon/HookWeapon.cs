using UnityEngine;
using System.Collections;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

public class HookWeapon : Weapon
{
    public const float approachTimeout = 0.4f;
    public const float hitOffset = 0.5f;

    public GameObject FlashEffect;
    public GameObject HitEffect;
    public float MainTextureLength = 1f;
    public float NoiseTextureLength = 1f;

    Vector4 mLength = new Vector4(1, 1, 1, 1);
    LineRenderer mLaser;
    ParticleSystem[] mEffects;
    ParticleSystem[] mHit;


    enum STATE
    {
        INIT,
        SHOOT,
        CONTACTED,
    }
    STATE mState = STATE.INIT;
    float mElapsedTime = 0f;
    Vector3 mStartPos = Vector3.zero;
    Vector3 mContactPos = Vector3.zero;
    Vector3 mMoveDir = Vector3.zero;
    Transform mAttachTr = null;

    protected override void onInit()
    {
        showLaser(false);
    }


    protected override bool onOpenFire(Vector3 targetPos)
    {
        float fireingDelay = 0.1f;

        Invoke("Firing", fireingDelay);

        return true;
    }

    protected override void onCeaseFire()
    {
        if (IsInvoking("Firing"))
            CancelInvoke("Firing");
    }

    void Firing()
    {
        if (weaponState != WeaponState.Firing)
        {
            return;
        }

        mState = STATE.SHOOT;
        Shoot(0);

        mActor.AddCondition(ActorConditionType.DontAttack);

        HitEffect.SetActive(true);
    }


    protected override void onCreateBullet()
    {
        mContactPos = Vector3.zero;

        Update();
        showLaser(true);
    }


    void onProjectileContactActor(GameActor otherActor, bool barrier)
    {
        if (mState != STATE.SHOOT)
            return;

        if (!otherActor.IsActive() || mActor.Team == otherActor.Team)
            return;
    }

    void onProjectileContactExtra(Collider other)
    {
        if (mState != STATE.SHOOT)
            return;
    }

    bool onProjectileDestroy(object args)
    {
        if (mState == STATE.CONTACTED)
        {
            // skip
        }
        else
        {
            resetWeapon();
        }
        return true;
    }

    public void OnHooking(Vector3 pos)
    {
        mState = STATE.CONTACTED;
        mContactPos = pos;
        mElapsedTime = 0f;

    }

    void resetWeapon()
    {
        if (mState == STATE.INIT)
            return;

        mActor.RemoveCondition(ActorConditionType.DontAttack);

        mState = STATE.INIT;
        mElapsedTime = 0f;
        HitEffect.SetActive(false);
        showLaser(false);
    }

    void showLaser(bool value)
    {
        if (mLaser != null)
        {
            mLaser.enabled = value;
        }
        if (mEffects != null)
        {
            foreach (var AllPs in mEffects)
            {
                if (value)
                    AllPs.Play();
                else
                    AllPs.Stop();
            }
        }
    }

    private void Awake()
    {
        mLaser = GetComponent<LineRenderer>();
        mEffects = GetComponentsInChildren<ParticleSystem>();
        mHit = HitEffect.GetComponentsInChildren<ParticleSystem>();
    }

    protected override void Update()
    {
        switch (mState)
        {
            case STATE.SHOOT:
                mLaser.SetPosition(0, mStartPos);
                FlashEffect.transform.position = mStartPos;

                break;
            case STATE.CONTACTED:
                mStartPos = mAttachTr.position;
                mLaser.SetPosition(0, mStartPos);
                mLaser.SetPosition(1, mContactPos);

                FlashEffect.transform.position = mStartPos;
                HitEffect.transform.position = mContactPos;

                mElapsedTime += Time.deltaTime;
                float t = Mathf.Min(1f, mElapsedTime / approachTimeout);
                if (t >= 1f)
                {
                    resetWeapon();
                }
                break;
            default:
                break;
        }
    }
}
