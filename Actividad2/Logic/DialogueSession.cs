using System;
using System.Collections.Generic;

namespace Actividad2.Logic
{
    //La clase de la partida del juego
    public class DialogueSession
    {
        private DialogMTree gameSesionTree;

        public DialogueNode CurrentNode { get; private set; }

        public List<string> History { get; } = new List<string>();


        public DialogueSession (DialogMTree tree)
        {
            if (tree != null)
            {
            gameSesionTree = tree;
            Restart();
            }
            else throw new ArgumentNullException(nameof(tree));
        }

        //Reinicia el juego: vuelve a la raiz y borra la historia de los hechos
        public void Restart()
        {
         CurrentNode = gameSesionTree.RootNode;
         History.Clear();  

        }
        //Averigua si la sesion esta terminada
        public bool IsFinished => CurrentNode == null || CurrentNode.IsEnding;

        //La eleccion del jugador
        public bool PlayerChoise (int choise)
        {
            
            if (CurrentNode == null || CurrentNode.IsEnding) return false;
            if (choise < 1 || choise > CurrentNode.Options.Count) return false;

            var option = CurrentNode.Options[choise - 1];
            History.Add(option.Text);
            CurrentNode = option.Target;
            return true;
        }





    }
}
