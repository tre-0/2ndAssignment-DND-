using System;
using Unity.Mathematics;
using UnityEditor.ShaderGraph.Legacy;
using UnityEngine;

public class Notes12 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    /* void Start()
     {
         helloWorld();
         printMessage("Wassup twin");
         printMessage(5.ToString());
     }

     // Update is called once per frame
     private void Update()
     {

     }
     [ContextMenu("judas")]
     void helloWorld()
     {
         Debug.Log("Hello world");
     }

     void printMessage(string Message)
     {
         Debug.Log(Message);
     }
     //or
     void printMessage(int Message)
     {
         Debug.Log(Message);
     }*/

    void start()
    {
        int total = addNumbers(5, 10);
        Debug.Log(total);
    }
    int addNumbers(int N1, int N2)
    //function signature: return type, name, parameters
    {
        int sum = N1 + N2;
        return sum;
    }
}
/*
SOLID design principles:

S- Single responsibility principle: A class should have only one reason to change. 
    It should have only one job or responsibility.
O- Open/closed principle: Software entities (classes, modules, functions, etc.) 
    should be open for extension but closed for modification.
L- Liskov substitution principle: Objects of a superclass should be replaceable with objects 
    of a subclass without affecting the correctness of the program.
I- Interface segregation principle: Clients should not be forced 
    to depend on interfaces they do not use.
D- Dependency inversion principle: High-level modules should not depend on low-level modules.

    Both should depend on abstractions. Abstractions should not depend on details. 
    Details should depend on abstractions.


Code principles:
DRY- Don't repeat yourself: Avoid code duplication by creating reusable functions or classes.
KISS- Keep it simple, stupid: Write code that is easy to understand and maintain. 
    Avoid unnecessary complexity.
YAGNI- You aren't gonna need it: Don't add functionality until it's necessary.
SOLID and code principles are guidelines that help developers write clean, maintainable, and scalable code. 
    They promote good design practices and help prevent common pitfalls in software development.
    
*/