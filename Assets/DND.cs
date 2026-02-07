using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class DND : MonoBehaviour
{
    [SerializeField]
    String characterName = "";
    //Serialized field for your character

    [SerializeField] 
    int proficiencyBonus = 0;
    //Serialized field for your proficiency bonus

    [SerializeField]
    bool finesseWeapon = false;
    //Serialized field for whether you are holding a finesse weapon or not

    [SerializeField]
    int strengthMod = 0;
    //Serialized field for your strength modifier

    [SerializeField]
    int dexMod = 0;
    //Serialized field for your dexterity modifier



    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    
    {

        int mainValue = 0;
        if (strengthMod <= -5 || strengthMod >= 5 || dexMod <= -5 || dexMod >= 5)
        {
            Debug.Log("Modifiers are only between -5 and 5. Change Modifiers");
        }
        // if any of the conditions are met, the program will not run until the variables are within range
        else
        {
                Unity.Mathematics.Random D20 = new Unity.Mathematics.Random((uint)UnityEngine.Random.Range(1, int.MaxValue));
            int randomNumber = D20.NextInt(1, 21);
            //random number generator for the d20 roll, it generates a random number between 1 and 20 inclusive

            Debug.Log(characterName + " rolls " + randomNumber);

            Unity.Mathematics.Random AC = new Unity.Mathematics.Random((uint)UnityEngine.Random.Range(1, int.MaxValue));
            int randomAC = AC.NextInt(10, 20);
            //random number generator for the enemy AC, it generates a random number between 10 and 20 inclusive

            if (finesseWeapon == true)

                if (dexMod > strengthMod)
                {
                    randomNumber += dexMod + proficiencyBonus;
                    mainValue = dexMod; 
                }
                //if finesseWeapon = true, then the dexMod will add onto the proficiency bonus
                else
                {
                    randomNumber += strengthMod + proficiencyBonus;
                    mainValue = strengthMod;
                }
                //if finesseWEapon = false, then the strengthMod will add onto the proficiency bonus

            else
            {
                randomNumber += strengthMod + proficiencyBonus;
                mainValue = strengthMod;
            }
            //defaults into using the strengthMod if finesseWeapon = false

            Debug.Log("Enemy AC is " +randomAC);
            //Enemy armor is shown

            Debug.Log(characterName + " has a total attack modifier of " + "+"(proficiencyBonus + mainValue));
            //Proficiency bonus is shown

            Debug.Log("Total attack roll is " + randomNumber);
            //Total attack roll is shown


            if (randomNumber > randomAC)
            {
                Debug.Log(characterName + " Slimes enemy out for " + randomNumber + " damage!");
            }
            //If total attack roll is greater than AC, then a hit is created and the damage is equal to the total attack roll
            else
            {
                Debug.Log(characterName + " Misses the attack with a pitiful " + randomNumber + "!" + " Nahhhh you miss twin...:skull:");
            }
        }   //If total attack roll is less than or equal to AC, then a miss is created and the damage is 0
    }

        
}
