using UnityEngine; using UnityEngine.SceneManagement;
namespace EpicToonFX { public partial class ETFXSceneManager:MonoBehaviour {
 public bool GUIHide,GUIHide2,GUIHide3,GUIHide4;
 void Load(string n){ if(Application.CanStreamedLevelBeLoaded(n)) SceneManager.LoadScene(n); else Debug.LogWarning("ETFX demo scene not included: "+n); }
 public void LoadScene2DDemo()=>Load("ETFX2DDemo"); public void LoadSceneCards()=>Load("ETFXCards"); public void LoadSceneCombat()=>Load("ETFXCombat");
 public void LoadSceneDecals()=>Load("ETFXDecals"); public void LoadSceneDecals2()=>Load("ETFXDecals2"); public void LoadSceneEmojis()=>Load("ETFXEmojis"); public void LoadSceneEmojis2()=>Load("ETFXEmojis2");
 public void LoadSceneExplosions()=>Load("ETFXExplosions"); public void LoadSceneExplosions2()=>Load("ETFXExplosions2"); public void LoadSceneFire()=>Load("ETFXFire"); public void LoadSceneOnomatopoeia()=>Load("ETFXOnomatopoeia");
 public void LoadSceneFireworks()=>Load("ETFXFireworks"); public void LoadSceneFlares()=>Load("ETFXFlares"); public void LoadSceneMagic()=>Load("ETFXMagic"); public void LoadSceneMagic2()=>Load("ETFXMagic2"); public void LoadSceneMagic3()=>Load("ETFXMagic3");
 public void LoadSceneMainDemo()=>Load("ETFXMainDemo"); public void LoadSceneMissiles()=>Load("ETFXMissiles"); public void LoadScenePortals()=>Load("ETFXPortals"); public void LoadScenePortals2()=>Load("ETFXPortals2");
 public void LoadScenePowerups()=>Load("ETFXPowerups"); public void LoadScenePowerups2()=>Load("ETFXPowerups2"); public void LoadScenePowerups3()=>Load("ETFXPowerups3"); public void LoadSceneSparkles()=>Load("ETFXSparkles");
 public void LoadSceneSwordCombat()=>Load("ETFXSwordCombat"); public void LoadSceneSwordCombat2()=>Load("ETFXSwordCombat2"); public void LoadSceneMoney()=>Load("ETFXMoney"); public void LoadSceneHealing()=>Load("ETFXHealing"); public void LoadSceneWind()=>Load("ETFXWind"); public void LoadSceneWater()=>Load("ETFXWater");
 private void Update(){ if(Input.GetKeyDown(KeyCode.Escape)){GUIHide=false;GUIHide2=false;GUIHide3=false;GUIHide4=false;} }
}}