using UnityEngine;
using Sirenix.OdinInspector; 
using HideInEdit = Sirenix.OdinInspector.HideInEditorModeAttribute;
public interface IHealth 
{ 
	public float MaxValue { get; }
	public float Value { get; } 
    public void Damage(float dmg );
    public void Heal(float heal, bool overheal = false);
}
