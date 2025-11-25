using UnityEngine;


public class Identity : MonoBehaviour
{
    public string Name;
    public int positionX;
    public int positionY;
    public OOPMapGenerator mapGenerator;


    public virtual bool Hit() => true;
}