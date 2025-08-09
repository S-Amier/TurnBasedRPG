using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CharacterData
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string characterName;

    [Space(10)]

    public int maxHealth;
    public int curHealth;

    [Space(10)]

    public int maxManaPoints;
    public int manaCurrentPoints;

    [Space(10)]

    public float maxlBPoints;
    public float curLBPoints;

    [Space(10)]

    public float speed;
    public float currentSpeed;

    [Space(10)]

    public CharacterState characterState;
    public CharacterTeam characterTeam;

}

public enum  CharacterTeam
{
    Friendly,
    Enemy
}
public enum CharacterState
{
   Loading,
   Idle,
   Ready,
   Attacked,
   Attacking
}


