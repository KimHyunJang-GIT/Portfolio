using UnityEngine;

using System;

// 접속 타입
public enum ConnectType
{
    Dev = 0,    // 개발
    LIve = 1,   // 플랫폼
}

public class GameConfig : ScriptableObject
{
	[Serializable]
	public class ConnectData
	{
		// game bundle version
		public int mBuildNumber;
		// Game Server ip + port
		public string mServerAddr;
		// Assetbundle path
		public string mAssetAddr;   
		public string mVideoAddr;

		public ConnectData(ConnectData data)
		{
			mBuildNumber = data.mBuildNumber;
			mServerAddr = data.mServerAddr;
			mAssetAddr = data.mAssetAddr;
			mVideoAddr = data.mVideoAddr;
		}
	}

	public ConnectType mConnectType;
    public string[] mVersionCode;   // Dev, QA, CBT, Real

	[Space(10)]
	[Header("Connect Data")]
	[SerializeField] private ConnectData mDevConnect;
	[SerializeField] private ConnectData mPlatformConnect;

	private ConnectData mConnectData = null;

	public void Initialize()
	{
		if (mConnectType == ConnectType.Dev)
			mConnectData = new ConnectData(mDevConnect);
		else 
			mConnectData = new ConnectData(mPlatformConnect);
	}

	public string ServerAddr
	{
		get { return mConnectData.mServerAddr; }
		set { mConnectData.mServerAddr = value; }
	}

	public string PatchAddr
	{
		get { return mConnectData.mAssetAddr; }
		set { mConnectData.mAssetAddr = value; }
	}

	public string GetVideoAddr
	{
		get { return mConnectData.mVideoAddr; }
	}

    // 플랫폼 별로 구분된 확장 주소 리턴
    public string GetPlatformAssetAddr()
	{
		string assetAddr = mConnectData.mAssetAddr;
	
	#if UNITY_ANDROID
//		assetAddr += "aos/";
	#elif UNITY_IOS
		assetAddr += "ios/";
	#endif

		return assetAddr;
	}

	// 에셋 버전 파일 주소 리턴
	public string GetAssetVersionAddr()
	{
		return string.Format("{0}version.txt", GetPlatformAssetAddr());
	}

	// 동영상 버전 파일 주소 리턴
	public string GetVideoVersionAddr()
	{
		return string.Format("{0}version.txt", mConnectData.mVideoAddr);
	}

	// 에셋 매니페스트 파일 주소 리턴
	public string GetAssetManifestAddr()
	{
		string manifestAddr = GetPlatformAssetAddr();

	#if UNITY_ANDROID
		manifestAddr += "Android";
	#elif UNITY_IOS
		manifestAddr += "iOS";
	#endif

		return manifestAddr;
	}

	// 비디오 데이터 로컬 경로
	public string GetVideoDirectory()
	{
		return string.Format("{0}/Videos", Application.streamingAssetsPath);
	}

	// 버전 코드 정보
	public string GetVersion()
	{
        string version = mVersionCode[0];
        string domain = mConnectType.ToString().ToLower();

        // real_v1.0.1.2
        return string.Format("{0}_v{1}.{2}", domain.ToLower(), version, mConnectData.mBuildNumber);
    }

	public void Import(GameConfig config)
	{
		mDevConnect = config.mDevConnect;
		mPlatformConnect = config.mPlatformConnect;
	}
}
