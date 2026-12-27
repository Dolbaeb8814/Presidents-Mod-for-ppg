using UnityEngine;

namespace Mod
{
   public class Mod
   {

       public static void Main()
       {
          ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = "Putin",
        DescriptionOverride = "DVIJUHA",
        CategoryOverride = ModAPI.FindCategory("Entities"),
        ThumbnailOverride = ModAPI.LoadSprite("Putin/PutinThumb.png"),
        AfterSpawn = (Instance) =>
        {
            var person = Instance.GetComponent<PersonBehaviour>();
            var skin = ModAPI.LoadTexture("Putin/Putin.png");
            var flesh = ModAPI.LoadTexture("Putin/Flesh.png");
            var bone = ModAPI.LoadTexture("Putin/Bone.png");
            person.SetBodyTextures(skin, flesh, bone, 1);


            var torso = person.Limbs[1].GetComponent<PhysicalBehaviour>();
            torso.OnUse += (activation) =>

            { 

              var findbomb =ModAPI.FindSpawnable("Atom Bomb").Prefab;
              Vector2 skyposition = (Vector2)torso.transform.position + new Vector2(50f, 50f);
              var bomb = UnityEngine.Object.Instantiate(findbomb, skyposition, Quaternion.identity);
              bomb.SendMessage("Use", new ActivationPropagation(), SendMessageOptions.DontRequireReceiver);
   
            };

          }
       }

     );

    }

  }

}
   

      
    
   


      



