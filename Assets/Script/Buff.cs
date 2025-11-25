using UnityEngine;


[System.Serializable]
public class Buff
{
    public string effectName;
    public float duration;
    public int magnitude;
    public bool isPositive;


    public Buff(string effectName, float duration, int magnitude, bool isPositive)
    {
        this.effectName = effectName;
        this.duration = duration;
        this.magnitude = magnitude;
        this.isPositive = isPositive;
    }
}