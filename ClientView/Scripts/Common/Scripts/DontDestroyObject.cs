#if UNITY
using System.Collections;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

public class DontDestroyObject : MonoBehaviour
{
    void Awake()
    {
        DisableDestroying();
    }

    public void DisableDestroying()
    {
        DontDestroyOnLoad(this);
    }
}

#endif
