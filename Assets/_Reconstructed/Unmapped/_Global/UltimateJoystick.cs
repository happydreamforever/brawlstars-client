// AUTO-RECONSTRUCTED PHASE-3 SKELETON
// Metadata/serialized-type recovery with Phase 9 reconstructed runtime behavior.
// Metadata type index: 6771, token: 0x0200000B

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class UltimateJoystick : global::UnityEngine.InputSystem.OnScreen.OnScreenControl, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IDragHandler, global::UnityEngine.EventSystems.IPointerUpHandler
{
    // field UnityEngine.Canvas <ParentCanvas>k__BackingField (token 0x04000023)
    // field UnityEngine.RectTransform <ParentCanvasTransform>k__BackingField (token 0x04000024)
    // field global::UnityEngine.UI.GraphicRaycaster <ParentCanvasRaycaster>k__BackingField (token 0x04000025)
    public global::UnityEngine.Vector2 parentCanvasSize; // field token 0x04000026
    // field UnityEngine.RectTransform <BaseTransform>k__BackingField (token 0x04000027)
    public global::UnityEngine.Vector2 defaultBasePosition; // field token 0x04000028
    public global::UnityEngine.Vector2 joystickBaseCenter; // field token 0x04000029
    public global::UnityEngine.Rect joystickRect; // field token 0x0400002A
    // field float <HorizontalAxis>k__BackingField (token 0x0400002B)
    // field float <VerticalAxis>k__BackingField (token 0x0400002C)
    // field bool <InputActive>k__BackingField (token 0x0400002D)
    public bool interactable; // field token 0x0400002E
    public int interactPointerId; // field token 0x0400002F
    public UnityEngine.RectTransform joystickBase; // field token 0x04000030
    public UnityEngine.RectTransform joystick; // field token 0x04000031
    public UltimateJoystick.Anchor anchor; // field token 0x04000032
    public float activationRange; // field token 0x04000033
    public bool customActivationRange; // field token 0x04000034
    public float activationWidth; // field token 0x04000035
    public float activationHeight; // field token 0x04000036
    public float activationPositionHorizontal; // field token 0x04000037
    public float activationPositionVertical; // field token 0x04000038
    public float joystickSize; // field token 0x04000039
    public float joystickRadius; // field token 0x0400003A
    public float radius; // field token 0x0400003B
    public float positionHorizontal; // field token 0x0400003C
    public float positionVertical; // field token 0x0400003D
    public UnityEngine.RectTransform relativeTransform; // field token 0x0400003E
    public global::UnityEngine.Vector2 relativeTransformSize; // field token 0x0400003F
    public global::UnityEngine.Vector2 relativeTransformPosition; // field token 0x04000040
    public float centerAngle; // field token 0x04000041
    public float orbitDistance; // field token 0x04000042
    public bool overridePositioning; // field token 0x04000043
    // field bool <IsOverridingPosition>k__BackingField (token 0x04000044)
    public global::UnityEngine.Vector2 inputRelativePosition; // field token 0x04000045
    public global::UnityEngine.Vector2 repositionConstraintMin; // field token 0x04000046
    public global::UnityEngine.Vector2 repositionConstraintMax; // field token 0x04000047
    public bool applyConstraintDuringOverride; // field token 0x04000048
    public string uniqueId; // field token 0x04000049
    public bool saveAsPlayerPrefs; // field token 0x0400004A
    public global::UnityEngine.Vector2 joystickPositionOverride; // field token 0x0400004B
    public float joystickSizeOverride; // field token 0x0400004C
    public object OnOverridePositioning; // field token 0x0400004D
    public UltimateJoystick.InputHandling inputHandling; // field token 0x0400004E
    public bool dynamicPositioning; // field token 0x0400004F
    public float gravity; // field token 0x04000050
    public float gravitySpeed; // field token 0x04000051
    public bool extendRadius; // field token 0x04000052
    public UltimateJoystick.Axis axis; // field token 0x04000053
    public float deadZone; // field token 0x04000054
    public float tapDecayRate; // field token 0x04000055
    public float currentTapTime; // field token 0x04000056
    public int tapCount; // field token 0x04000057
    public object OnTapAchieved; // field token 0x04000058
    public global::System.Action OnTapReleased; // field token 0x04000059
    public bool transmitEventData; // field token 0x0400005A
    public object dragHandlers; // field token 0x0400005B
    public object pointerUpHandlers; // field token 0x0400005C
    public UnityEngine.GameObject[] transmittedObjects; // field token 0x0400005D
    public bool eventDataCalculated; // field token 0x0400005E
    public bool disableVisuals; // field token 0x0400005F
    public bool inputTransition; // field token 0x04000060
    public float transitionUntouchedDuration; // field token 0x04000061
    public float transitionTouchedDuration; // field token 0x04000062
    public float fadeInSpeed; // field token 0x04000063
    public float fadeOutSpeed; // field token 0x04000064
    public float scaleInSpeed; // field token 0x04000065
    public float scaleOutSpeed; // field token 0x04000066
    public bool useFade; // field token 0x04000067
    public global::UnityEngine.CanvasGroup joystickGroup; // field token 0x04000068
    public float fadeUntouched; // field token 0x04000069
    public float fadeTouched; // field token 0x0400006A
    public bool useScale; // field token 0x0400006B
    public float scaleTouched; // field token 0x0400006C
    public bool showHighlight; // field token 0x0400006D
    public global::UnityEngine.Color highlightColor; // field token 0x0400006E
    public UnityEngine.UI.Image highlightBase; // field token 0x0400006F
    public UnityEngine.UI.Image highlightJoystick; // field token 0x04000070
    public bool showTension; // field token 0x04000071
    public global::UnityEngine.Color tensionColorNone; // field token 0x04000072
    public global::UnityEngine.Color tensionColorFull; // field token 0x04000073
    public UltimateJoystick.TensionType tensionType; // field token 0x04000074
    public float rotationOffset; // field token 0x04000075
    public float tensionDeadZone; // field token 0x04000076
    public object TensionAccents; // field token 0x04000077
    public object UltimateJoysticks; // field token 0x04000078
    public string joystickName; // field token 0x04000079
    public string _controlPath; // field token 0x0400007A
    public global::System.Action OnPointerDownCallback; // field token 0x0400007B
    public global::System.Action OnDragCallback; // field token 0x0400007C
    public global::System.Action OnPointerUpCallback; // field token 0x0400007D
    public global::System.Action OnUpdatePositioning; // field token 0x0400007E
    public float radiusModifier; // field token 0x0400007F

    public global::UnityEngine.Canvas ParentCanvas { get; set; }
    public global::UnityEngine.RectTransform ParentCanvasTransform { get; set; }
    public global::UnityEngine.UI.GraphicRaycaster ParentCanvasRaycaster { get; set; }
    public global::UnityEngine.RectTransform BaseTransform { get; set; }
    public float HorizontalAxis { get; private set; }
    public float VerticalAxis { get; private set; }
    public bool InputActive { get; private set; }
    public bool Interactable { get { return interactable; } set { interactable=value; if(!value)ResetJoystick(); } }
    public global::UnityEngine.RectTransform JoystickBase { get { return joystickBase; } }
    public global::UnityEngine.RectTransform Joystick { get { return joystick; } }
    public global::UnityEngine.Color BaseColor { get { return highlightBase!=null?highlightBase.color:Color.white; } set { if(highlightBase!=null)highlightBase.color=value; } }
    public bool IsOverridingPosition { get; private set; }
    public global::UnityEngine.Color HighlightColor { get { return highlightColor; } set { UpdateHighlightColor(value); } }
    public global::UnityEngine.Color TensionColorNone { get { return tensionColorNone; } set { tensionColorNone=value;TensionAccentDisplay(); } }
    public global::UnityEngine.Color TensionColorFull { get { return tensionColorFull; } set { tensionColorFull=value;TensionAccentDisplay(); } }
    protected override string controlPathInternal { get { return _controlPath; } set { _controlPath=value; } }
    private static readonly Dictionary<string,UltimateJoystick> RuntimeJoysticks=new Dictionary<string,UltimateJoystick>(StringComparer.OrdinalIgnoreCase);
    private Vector2 recoveredAuthoredSize;

    public void add_OnOverridePositioning(object value) { if(OnOverridePositioning==null)OnOverridePositioning=value; }
    public void remove_OnOverridePositioning(object value) { if(ReferenceEquals(OnOverridePositioning,value))OnOverridePositioning=null; }
    public void add_OnTapAchieved(object value) { if(OnTapAchieved==null)OnTapAchieved=value; }
    public void remove_OnTapAchieved(object value) { if(ReferenceEquals(OnTapAchieved,value))OnTapAchieved=null; }
    public void add_OnTapReleased(global::System.Action value) { OnTapReleased+=value; }
    public void remove_OnTapReleased(global::System.Action value) { OnTapReleased-=value; }
    public void add_OnPointerDownCallback(global::System.Action value) { OnPointerDownCallback+=value; }
    public void remove_OnPointerDownCallback(global::System.Action value) { OnPointerDownCallback-=value; }
    public void add_OnDragCallback(global::System.Action value) { OnDragCallback+=value; }
    public void remove_OnDragCallback(global::System.Action value) { OnDragCallback-=value; }
    public void add_OnPointerUpCallback(global::System.Action value) { OnPointerUpCallback+=value; }
    public void remove_OnPointerUpCallback(global::System.Action value) { OnPointerUpCallback-=value; }
    public void add_OnUpdatePositioning(global::System.Action value) { OnUpdatePositioning+=value; }
    public void remove_OnUpdatePositioning(global::System.Action value) { OnUpdatePositioning-=value; }
    private void Awake() { interactable=true;interactPointerId=int.MinValue;joystickBase=joystickBase!=null?joystickBase:transform as RectTransform;joystick=joystick!=null?joystick:(joystickBase!=null&&joystickBase.childCount>0?joystickBase.GetChild(0) as RectTransform:null);BaseTransform=joystickBase;if(joystickBase!=null){defaultBasePosition=joystickBase.anchoredPosition;recoveredAuthoredSize=joystickBase.sizeDelta;}ResolveCanvas();UpdatePositionValues();ResetJoystick();if(!string.IsNullOrEmpty(joystickName))RuntimeJoysticks[joystickName]=this; }
    private void Start() { RestoreAuthoredLayout(); }
    private void Update() { if(inputTransition){float target=InputActive?fadeTouched:fadeUntouched;if(useFade&&joystickGroup!=null)joystickGroup.alpha=Mathf.MoveTowards(joystickGroup.alpha,target,(InputActive?fadeInSpeed:fadeOutSpeed)*Time.unscaledDeltaTime);if(useScale&&joystickBase!=null){float sc=InputActive?scaleTouched:1f;joystickBase.localScale=Vector3.MoveTowards(joystickBase.localScale,Vector3.one*sc,(InputActive?scaleInSpeed:scaleOutSpeed)*Time.unscaledDeltaTime);}}if(currentTapTime>0f){currentTapTime-=Time.unscaledDeltaTime;if(currentTapTime<=0f)tapCount=0;} }
    private void OnDestroy() { if(!string.IsNullOrEmpty(joystickName)&&RuntimeJoysticks.TryGetValue(joystickName,out var j)&&j==this)RuntimeJoysticks.Remove(joystickName); }
    private void OnTransformParentChanged() { ResolveCanvas();UpdatePositionValues(); }
    private void OnApplicationFocus(bool focus) { if(!focus)ResetJoystick(); }
    public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData) { if(eventData!=null)OnInputDown(eventData.position,eventData.pointerId); }
    private void OnInputDown(global::UnityEngine.Vector2 inputPosition, int pointerId) { if(!interactable||InputActive)return;InputActive=true;interactPointerId=pointerId;if(dynamicPositioning&&joystickBase!=null){RectTransformUtility.ScreenPointToLocalPointInRectangle(ParentCanvasTransform,inputPosition,ParentCanvas!=null?ParentCanvas.worldCamera:null,out var local);joystickBase.anchoredPosition=local;UpdateJoystickCenter();}ProcessInput(inputPosition);tapCount++;currentTapTime=Mathf.Max(.05f,tapDecayRate);RecoveredConcreteRuntime.InvokeEvent(OnTapAchieved,tapCount);OnPointerDownCallback?.Invoke(); }
    public void OnDrag(global::UnityEngine.EventSystems.PointerEventData eventData) { if(eventData==null||!InputActive||eventData.pointerId!=interactPointerId)return;OnInputDrag(eventData.position); }
    private void OnInputDrag(global::UnityEngine.Vector2 inputPosition) { ProcessInput(inputPosition);OnDragCallback?.Invoke(); }
    public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData) { if(!InputActive||eventData==null||eventData.pointerId!=interactPointerId)return;OnInputUp(eventData.position); }
    private void OnInputUp(global::UnityEngine.Vector2 inputPosition) { InputActive=false;interactPointerId=int.MinValue;OnTapReleased?.Invoke();OnPointerUpCallback?.Invoke();ResetJoystick(); }
    private void ProcessInput(global::UnityEngine.Vector2 inputPosition) { if(joystickBase==null)return;Vector2 local;if(ParentCanvasTransform!=null)RectTransformUtility.ScreenPointToLocalPointInRectangle(ParentCanvasTransform,inputPosition,ParentCanvas!=null?ParentCanvas.worldCamera:null,out local);else local=inputPosition;Vector2 delta=local-joystickBase.anchoredPosition;float r=Mathf.Max(1f,radius>0f?radius:joystickRadius>0f?joystickRadius:joystickBase.rect.width*.5f);Vector2 normalized=delta/r;if(!extendRadius)normalized=Vector2.ClampMagnitude(normalized,1f);float mag=normalized.magnitude;if(mag<Mathf.Clamp01(deadZone))normalized=Vector2.zero;else if(mag>0f)normalized=normalized.normalized*Mathf.InverseLerp(deadZone,1f,Mathf.Min(1f,mag));if(axis==Axis.X)normalized.y=0f;else if(axis==Axis.Y)normalized.x=0f;HorizontalAxis=normalized.x;VerticalAxis=normalized.y;if(joystick!=null)joystick.anchoredPosition=Vector2.ClampMagnitude(delta,r);SendValueToControl(new Vector2(HorizontalAxis,VerticalAxis));TensionAccentDisplay(); }
    private void UpdateJoystickCenter() { joystickBaseCenter=joystickBase!=null?joystickBase.anchoredPosition:Vector2.zero;if(joystickBase!=null){Vector3[] corners=new Vector3[4];joystickBase.GetWorldCorners(corners);joystickRect=new Rect(corners[0],corners[2]-corners[0]);} }
    private void TensionAccentDisplay() { if(!showTension)return;Color c=Color.Lerp(tensionColorNone,tensionColorFull,GetDistance());if(highlightBase!=null)highlightBase.color=c;if(highlightJoystick!=null)highlightJoystick.color=c; }
    private void TensionAccentReset() { if(highlightBase!=null)highlightBase.color=tensionColorNone;if(highlightJoystick!=null)highlightJoystick.color=tensionColorNone; }
    private void UpdatePositionValues() { ResolveCanvas();if(ParentCanvasTransform!=null)parentCanvasSize=ParentCanvasTransform.rect.size;if(joystickBase!=null){defaultBasePosition=joystickBase.anchoredPosition;joystickRadius=joystickBase.rect.width*.5f;radius=Mathf.Max(1f,joystickRadius* (radiusModifier>0f?radiusModifier:1f));UpdateJoystickCenter();} }
    private void ResetJoystick() { InputActive=false;HorizontalAxis=VerticalAxis=0f;if(joystick!=null)joystick.anchoredPosition=Vector2.zero;SendValueToControl(Vector2.zero);TensionAccentReset(); }
    private static string FormatDebug(string error, string solution, string objectName) { return string.Format("{0}: {1}. {2}",string.IsNullOrEmpty(objectName)?"UltimateJoystick":objectName,error??"",solution??""); }
    public void UpdatePositioning(float horizontalPosition, float verticalPosition, float size) { positionHorizontal=horizontalPosition;positionVertical=verticalPosition;joystickSize=size;if(joystickBase!=null){Vector2 area=ParentCanvasTransform!=null?ParentCanvasTransform.rect.size:new Vector2(Screen.width,Screen.height);joystickBase.anchoredPosition=new Vector2((horizontalPosition-.5f)*area.x,(verticalPosition-.5f)*area.y);if(size>0f)joystickBase.sizeDelta=Vector2.one*size;}UpdatePositionValues();if(saveAsPlayerPrefs&&!string.IsNullOrEmpty(uniqueId)){PlayerPrefs.SetFloat("UltimateJoystick."+uniqueId+".x",horizontalPosition);PlayerPrefs.SetFloat("UltimateJoystick."+uniqueId+".y",verticalPosition);PlayerPrefs.SetFloat("UltimateJoystick."+uniqueId+".size",size);PlayerPrefs.Save();}OnUpdatePositioning?.Invoke(); }
    public void UpdatePositioning() { UpdatePositioning(positionHorizontal,positionVertical,joystickSize); }
    public float GetHorizontalAxis() { return HorizontalAxis; }
    public float GetVerticalAxis() { return VerticalAxis; }
    public float GetHorizontalAxisRaw() { return Mathf.Approximately(HorizontalAxis,0f)?0f:Mathf.Sign(HorizontalAxis); }
    public float GetVerticalAxisRaw() { return Mathf.Approximately(VerticalAxis,0f)?0f:Mathf.Sign(VerticalAxis); }
    public float GetDistance() { return Mathf.Clamp01(new Vector2(HorizontalAxis,VerticalAxis).magnitude); }
    public bool GetInputActive() { return InputActive; }
    public float GetAngle() { return Mathf.Atan2(HorizontalAxis,VerticalAxis)*Mathf.Rad2Deg; }
    public void Disable() { interactable=false;ResetJoystick();if(disableVisuals&&joystickBase!=null)joystickBase.gameObject.SetActive(false); }
    public void Enable() { interactable=true;if(joystickBase!=null)joystickBase.gameObject.SetActive(true); }
    public void RestoreAuthoredLayout() { if(joystickBase!=null){joystickBase.anchoredPosition=defaultBasePosition;if(recoveredAuthoredSize.sqrMagnitude>0f)joystickBase.sizeDelta=recoveredAuthoredSize;}UpdatePositionValues(); }
    public bool InputInRange(global::UnityEngine.Vector2 inputPosition) { if(joystickBase==null)return true;Vector2 center=RectTransformUtility.WorldToScreenPoint(ParentCanvas!=null?ParentCanvas.worldCamera:null,joystickBase.position);float canvasScale=ParentCanvas!=null?Mathf.Max(.01f,ParentCanvas.scaleFactor):1f;float visualRadius=Mathf.Max(joystickBase.rect.width,joystickBase.rect.height)*canvasScale*.5f;return Vector2.Distance(inputPosition,center)<=visualRadius*Mathf.Max(1f,activationRange); }
    public void StartOverridePositioning() { IsOverridingPosition=true;UpdatePositioningOverride();RecoveredConcreteRuntime.InvokeEvent(OnOverridePositioning,true); }
    public void StopOverridePositioning() { IsOverridingPosition=false;RecoveredConcreteRuntime.InvokeEvent(OnOverridePositioning,false); }
    public void SetOverridePosition(float horizontalPosition, float verticalPosition) { joystickPositionOverride=new Vector2(horizontalPosition,verticalPosition);if(IsOverridingPosition)UpdatePositioningOverride(); }
    public void SetOverrideSize(float newSize) { joystickSizeOverride=newSize;if(IsOverridingPosition)UpdatePositioningOverride(); }
    public void ResetOverridePositioning() { joystickPositionOverride=new Vector2(positionHorizontal,positionVertical);joystickSizeOverride=joystickSize;UpdatePositioningOverride(); }
    private void UpdatePositioningOverride() { if(!IsOverridingPosition)return;float x=joystickPositionOverride.x,y=joystickPositionOverride.y;if(applyConstraintDuringOverride){x=Mathf.Clamp(x,repositionConstraintMin.x,repositionConstraintMax.x);y=Mathf.Clamp(y,repositionConstraintMin.y,repositionConstraintMax.y);}UpdatePositioning(x,y,joystickSizeOverride>0f?joystickSizeOverride:joystickSize); }
    private static bool JoystickConfirmed(string joystickName) { return !string.IsNullOrEmpty(joystickName)&&ReturnComponent(joystickName)!=null; }
    public static UltimateJoystick ReturnComponent(string joystickName) { if(string.IsNullOrEmpty(joystickName))return null;if(RuntimeJoysticks.TryGetValue(joystickName,out var j)&&j!=null)return j;var all=UnityEngine.Object.FindObjectsByType<UltimateJoystick>(FindObjectsSortMode.None);for(int i=0;i<all.Length;i++)if(string.Equals(all[i].joystickName,joystickName,StringComparison.OrdinalIgnoreCase)){RuntimeJoysticks[joystickName]=all[i];return all[i];}return null; }
    public static float GetHorizontalAxis(string joystickName) { var j=ReturnComponent(joystickName);return j!=null?j.GetHorizontalAxis():0f; }
    public static float GetVerticalAxis(string joystickName) { var j=ReturnComponent(joystickName);return j!=null?j.GetVerticalAxis():0f; }
    public static float GetHorizontalAxisRaw(string joystickName) { var j=ReturnComponent(joystickName);return j!=null?j.GetHorizontalAxisRaw():0f; }
    public static float GetVerticalAxisRaw(string joystickName) { var j=ReturnComponent(joystickName);return j!=null?j.GetVerticalAxisRaw():0f; }
    public static float GetDistance(string joystickName) { var j=ReturnComponent(joystickName);return j!=null?j.GetDistance():0f; }
    public static bool GetInputActive(string joystickName) { var j=ReturnComponent(joystickName);return j!=null&&j.GetInputActive(); }
    public static float GetAngle(string joystickName) { var j=ReturnComponent(joystickName);return j!=null?j.GetAngle():0f; }
    public static void Disable(string joystickName) { var j=ReturnComponent(joystickName);if(j!=null)j.Disable(); }
    public static void Enable(string joystickName) { var j=ReturnComponent(joystickName);if(j!=null)j.Enable(); }
    public static bool InputInRange(string joystickName, global::UnityEngine.Vector2 inputPosition) { var j=ReturnComponent(joystickName);return j!=null&&j.InputInRange(inputPosition); }
    public bool GetJoystickState() { return interactable&&isActiveAndEnabled; }
    public static bool GetJoystickState(string joystickName) { var j=ReturnComponent(joystickName);return j!=null&&j.GetJoystickState(); }
    public void UpdateHighlightColor(global::UnityEngine.Color newColor) { highlightColor=newColor;if(highlightBase!=null)highlightBase.color=newColor;if(highlightJoystick!=null)highlightJoystick.color=newColor; }
    public void UpdateTensionColors(global::UnityEngine.Color newTensionNone, global::UnityEngine.Color newTensionFull) { tensionColorNone=newTensionNone;tensionColorFull=newTensionFull;TensionAccentDisplay(); }
    public static UltimateJoystick GetUltimateJoystick(string joystickName) { return ReturnComponent(joystickName); }
    public bool GetTapCount(int targetTapCount) { return tapCount>=Mathf.Max(1,targetTapCount); }
    public static bool GetTapCount(string joystickName) { var j=ReturnComponent(joystickName);return j!=null&&j.tapCount>0; }
    public void DisableJoystick() { Disable(); }
    public static void DisableJoystick(string joystickName) { Disable(joystickName); }
    public void EnableJoystick() { Enable(); }
    public static void EnableJoystick(string joystickName) { Enable(joystickName); }
    private void ResolveCanvas() { ParentCanvas=GetComponentInParent<Canvas>();ParentCanvasTransform=ParentCanvas!=null?ParentCanvas.transform as RectTransform:null;ParentCanvasRaycaster=ParentCanvas!=null?ParentCanvas.GetComponent<global::UnityEngine.UI.GraphicRaycaster>():null; }


    public enum Anchor
    {
        Left = 0,
        Right = 1,
        RelativeToTransform = 2,
        OrbitTransform = 3
    }

    public enum InputHandling
    {
        EventSystem = 0,
        TouchInputExclusive = 1
    }

    public enum Axis
    {
        Both = 0,
        X = 1,
        Y = 2
    }

    public enum TensionType
    {
        Directional = 0,
        Free = 1
    }
}
