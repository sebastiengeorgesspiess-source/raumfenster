using UnityEngine;
using UnityEngine.XR;
using Unity.XR.XREAL;
using System;

public sealed class EyeHud : MonoBehaviour
{
    public Material surface; Transform panel;
    TextMesh clock, status, info, action;
    MeshRenderer preview;
    XREALRGBCameraTexture eye;
    bool pinned, running, placed;
    float scale = 1, lastFrame, next;
    ulong stamp;
    string message = "Eye aus";
    Vector2 start;
    float down;
    TextMesh Label(string value,float x,float y,float size,Color color){
        var t=new GameObject("Label").AddComponent<TextMesh>();
        t.transform.SetParent(panel,false);
        t.transform.localPosition=new Vector3(x,y,0);
        t.fontSize=64; t.characterSize=size/6; t.anchor=TextAnchor.MiddleLeft;
        t.color=color; t.text=value; return t;
    }
    MeshRenderer Block(float x,float y,float w,float h,Color color){
        var q=GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(q.GetComponent<Collider>());
        q.transform.SetParent(panel,false);
        q.transform.localPosition=new Vector3(x,y,.01f);
        q.transform.localScale=new Vector3(w,h,1);
        var r=q.GetComponent<MeshRenderer>();
        r.material=new Material(surface);
        var tex=new Texture2D(1,1); tex.SetPixel(0,0,color); tex.Apply();
        r.material.mainTexture=tex; return r;
    }
    void Start(){
        panel=new GameObject("Eye HUD").transform;
        panel.SetParent(transform,false);
        panel.localPosition=Vector3.forward*1.6f;
        var mint=new Color(.27f,1,.8f);
        Block(0,0,1.04f,.46f,new Color(.025f,.075f,.12f));
        Block(-.49f,0,.006f,.39f,mint);
        Label("XREAL   /   EYE LAB",-.45f,.165f,.024f,mint);
        clock=Label("",-.45f,.065f,.083f,Color.white);
        status=Label("",-.45f,-.025f,.026f,Color.white);
        info=Label("",-.45f,-.085f,.024f,mint);
        action=Label("",-.45f,-.17f,.021f,Color.white);
        preview=Block(.30f,.06f,.33f,.186f,Color.white);
        preview.transform.localPosition=new Vector3(.30f,.06f,-.005f);
        preview.enabled=false;
    }
    void Update(){
        var device=InputDevices.GetDeviceAtXRNode(XRNode.Head);
        if(device.TryGetFeatureValue(CommonUsages.centerEyeRotation,out Quaternion rot)) transform.localRotation=rot;
        bool pos=device.TryGetFeatureValue(CommonUsages.centerEyePosition,out Vector3 xyz);
        if(pos) transform.localPosition=xyz;
        
#if ENABLE_INPUT_SYSTEM
        var pointer=UnityEngine.InputSystem.Pointer.current;
        bool press=pointer!=null && pointer.press.wasPressedThisFrame;
        bool release=pointer!=null && pointer.press.wasReleasedThisFrame;
        Vector2 point=pointer==null?Vector2.zero:pointer.position.ReadValue();
#else
        bool press=Input.GetMouseButtonDown(0), release=Input.GetMouseButtonUp(0);
        Vector2 point=Input.mousePosition;
#endif
        if(press){ start=point; down=Time.unscaledTime; placed=true; }
        if(placed && release){
            placed=false;
            Vector2 delta=point-start;
            if(Mathf.Abs(delta.y)>Screen.height*.07f){
                scale=Mathf.Clamp(scale+delta.y/Screen.height,.55f,1.15f);
                panel.localScale=Vector3.one*scale;
            } else if(Time.unscaledTime-down>.75f) ToggleEye();
            else {
                pinned=!pinned;
                panel.SetParent(pinned?null:transform,true);
                if(!pinned){panel.localPosition=Vector3.forward*1.6f; panel.localRotation=Quaternion.identity;}
            }
        }
        float now=Time.unscaledTime;
        if(running && eye && eye.GetTimeStamp()!=stamp){
            stamp=eye.GetTimeStamp(); var channels=eye.GetYUVFormatTextures();
            var y=channels!=null && channels.Length>0 ? channels[0] : null;
            if(y){lastFrame=now; preview.material.mainTexture=y; preview.enabled=true;}
        }
        if(now<next)return;
        next=now+.2f;
        clock.text=DateTime.Now.ToString("HH:mm:ss");
        string mode="Editor";
#if UNITY_ANDROID && !UNITY_EDITOR
        mode=XRSettings.isDeviceActive ? XREALPlugin.GetTrackingType().ToString() : "XR inaktiv";
#endif
        status.text=mode+"   /   "+(pos?"Position empfangen":"Keine Positionsdaten");
        if(running && now-lastFrame>2)preview.enabled=false;
        info.text=(pinned?"Raum":"Kopf")+"   /   "+(running?(preview.enabled?"Eye live · Graustufen":"Kein neues Bild"):message);
        action.text="Tippen  "+(pinned?"Zentrieren":"Fixieren")+"     |     Halten  Eye an/aus     |     Wischen  Grösse";
    }
    void ToggleEye(){
        if(running){StopEye();return;}
#if UNITY_ANDROID && !UNITY_EDITOR
        if(!XRSettings.isDeviceActive){message="XR inaktiv";return;}
        if(!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.CAMERA")){
            message="Kamera erlauben, erneut halten";
            UnityEngine.Android.Permission.RequestUserPermission("android.permission.CAMERA");return;
        }
        eye=XREALRGBCameraTexture.CreateSingleton();
        if(!eye){message="Eye nicht verfügbar";return;}
        stamp=eye.GetTimeStamp();
        running=eye.StartCapture();
        if(!running) message="Start fehlgeschlagen";
#else
        message="Eye nur auf Android";
#endif
    }
    void StopEye(){
        if(running && eye)eye.StopCapture();
        running=false; message="Eye aus";
        if(preview)preview.enabled=false;
    }
    void OnApplicationPause(bool paused){if(paused){placed=false;StopEye();}}
    void OnDisable(){StopEye();}
    void OnDestroy(){if(panel) Destroy(panel.gameObject);}
}
