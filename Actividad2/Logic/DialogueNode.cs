
using System.Collections.Generic;

namespace Actividad2
{
    //Opcion que elige el jugador
    public class DialogueOption
    {

        public string Text { get; }
        //Target es el nodo del dialogo al que lleva
        public DialogueNode Target { get; }
        public DialogueOption(string text, DialogueNode target)
        {
            Text = text;
            Target = target;
        }

    }

    public class DialogueNode
    {
        public string Id { get; }
        public string Text { get; }
        public List<DialogueOption> Options { get; } = new List<DialogueOption>();
        //Puntos de recompensa por llegar al final del dialogo
        public int Points { get; }
        //Comprueba si deberiamos de obtener el item de recompensa o no, y en el caso positivo devuelve ID
        public int? RewardItemID { get; }
        //Comprueba si hay mas opciones en la lista de dialogo
        public bool IsEnding => Options.Count == 0;

        public DialogueNode(string id, string text, List<DialogueOption> options, int points = 0, int? rewardItemID = null)
        {
            Id = id;
            Text = text;
            Options = options;
            Points = points;
            RewardItemID = rewardItemID;
        }
    }
}
