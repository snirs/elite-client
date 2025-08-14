
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System;
using UnityEngine;

[Serializable]
public class LocalData  {

	//public string token;
	//public string userName;
	//public long userId;
	//public int avatarId;
	//public string uuid;
	//public string fbAuthToken;
	//private static LocalData instance;
	//private static object locker = new System.Object();

	//public Table currentTable;

	//public static LocalData getInstance()
	//{
	//	if (instance == null) {
	//			load();
	//	}
	//	return instance;
	//}

 //   public static void clear()
 //   {
	//	if (instance == null) return;
	//	instance.userId = 0;
	//	instance.fbAuthToken = null;
	//	instance.token = null;
	//	instance.save();
 //   }

	//public void save() {

	//	lock (locker)
	//	{
	//		using (FileStream file = File.Create(GetApplicationPath2() + "/unity.lib"))
	//		{
	//			BinaryFormatter bf = new BinaryFormatter();
	//			try {
	//			bf.Serialize(file, instance);
	//			}
	//			catch (Exception ex) {
	//				Debug.Log(ex.Message);
	//			}
	//			file.Close();
	//		}

	//	}

	//}

	//private static void load(){
	//	BinaryFormatter bf;

	//	try {

			
	//		string filename = GetApplicationPath2() + "/unity.lib";
	//		if (File.Exists(filename))
	//		{
	//			bf = new BinaryFormatter();
	//			FileStream file = File.Open(filename, FileMode.Open);
	//			instance = (LocalData) bf.Deserialize(file);     
	//			file.Close();
	//		}
	//		else {
	//			instance = new LocalData();
	//		}
	//	} 
	//	catch (Exception ex) {
			
	//		Debug.Log(ex.Message);
	//		instance = new LocalData();
	//	}

	//}

	//private static string _appPath = null;
	//public static string GetApplicationPath2()
	//{
	//	if (_appPath == null)
	//	{
	//		_appPath = "";
	//		#if UNITY_ANDROID && !UNITY_EDITOR
	//		try 
	//		{
	//		IntPtr obj_context = AndroidJNI.FindClass("android/content/ContextWrapper");
	//		IntPtr method_getFilesDir = AndroidJNIHelper.GetMethodID(obj_context, "getFilesDir", "()Ljava/io/File;");

	//		using (AndroidJavaClass cls_UnityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) 
	//		{
	//		using (AndroidJavaObject obj_Activity = cls_UnityPlayer.GetStatic<AndroidJavaObject>("currentActivity")) 
	//		{
	//		IntPtr file = AndroidJNI.CallObjectMethod(obj_Activity.GetRawObject(), method_getFilesDir, new jvalue[0]);
	//		IntPtr obj_file = AndroidJNI.FindClass("java/io/File");
	//		IntPtr method_getAbsolutePath = AndroidJNIHelper.GetMethodID(obj_file, "getAbsolutePath", "()Ljava/lang/String;");   

	//		_appPath = AndroidJNI.CallStringMethod(file, method_getAbsolutePath, new jvalue[0]);                    
	//		if(_appPath != null) 
	//		{
	//		Debug.Log("Got internal path: " + _appPath);
	//		}
	//		else 
	//		{
	//		Debug.Log("Using fallback path");
	//		_appPath = "/data/data/com.spear.cars321/files";
	//		}
	//		}
	//		}
	//		}
	//		catch(Exception e) 
	//		{
	//		Debug.Log("exception: " + e.ToString());
	//		_appPath = "/data/data/com.spear.cars321/files";
	//		}
	//		#else
	//		_appPath = Application.persistentDataPath;// _appPath = Application.persistentDataPath + "else";
	//		#endif


	//	}

	//	return _appPath;
	//}
}
