// FUNCTIONAL RECONSTRUCTION PHASE-6
using UnityEngine;
public partial class ShowdownBoostController : MonoBehaviour
{
    public bool get;
    private void OnEnable(){get=false;}
    private void OnTriggerEnter(Collider other){if(get||other==null)return;var p=other.GetComponentInParent<PersonController>();if(p==null||p.death)return;get=true;p.AddShowdownBoost();gameObject.SetActive(false);}
}
