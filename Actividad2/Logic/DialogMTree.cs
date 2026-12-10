
using System;
using System.Text;
using System.Collections.Generic;
namespace Actividad2.Logic
{
    //La clase del arbol del dialogo donde cada nodo puede tener multiples hijos "n" 
    public class DialogMTree
    {
        public DialogueNode RootNode { get; private set; }
        public bool IsEmpty => RootNode == null;

        //Creacion del nodo raiz
        public DialogueNode CreateRootNode(string id, string text)
        {
            RootNode = new DialogueNode(id, text, new List<DialogueOption>(),0,null);
            return RootNode;
        }

        //inserta a un hijo bajo un padre y lo devuelve al hijo
        public DialogueNode AddChildNode(DialogueNode parent, string optionText, string id, string text, int points = 0, int? rewardItemId = null)
        {
            if (parent == null) throw new ArgumentNullException(nameof(parent));

            var child = new DialogueNode(id, text,new List<DialogueOption>(), points, rewardItemId);

            parent.Options.Add(new DialogueOption(optionText, child));
            return child;
        }

        public int CountNodes() => CountNodes(RootNode);

        //Calcular la cantidad de nodos del dialogo
        private int CountNodes(DialogueNode node) 
        {
            if (node == null) return 0;
            int totalNodes = 1;
            foreach(var opt in node.Options)
            {
                totalNodes += CountNodes(opt.Target);

            }
            return totalNodes;
        }

        public int Depth() => Depth(RootNode);

        //Calcula cual es el nivel maximo que tienen los hijos de profundidad
        private static int Depth(DialogueNode node)
        {
            if (node == null) return 0;
            int childLevel = 0;
            foreach (var opt in node.Options)
            {
                childLevel = Math.Max(childLevel, Depth(opt.Target));
            }
            return 1 + childLevel;
        }

        public int CountLeaves() => CountLeaves(RootNode);


        //contar finales del dialogo
        private int CountLeaves(DialogueNode node)
        {
            if (node == null) return 0;
            if (node.IsEnding) return 1;
            int totalLeaves = 0;
            foreach (var option in node.Options)
            {
                totalLeaves += CountLeaves(option.Target);

            }
            return totalLeaves;
        }

        public DialogueNode FindWithID(string id) => FindWithID(RootNode,id);
        //Buscar el nodo con su id
        private static DialogueNode FindWithID(DialogueNode node,string id)
        {
            if (node == null) return null;
            if(node.Id == id) return node;

            foreach (var opt in node.Options)
            {
                var desiredNode = FindWithID(opt.Target, id);
                if (desiredNode != null) return desiredNode;
            }
            return null; //nodo no encontrado
        }

        public string ShowStructure()
        {
            if (IsEmpty) return ("Arbol vacio");

            var stringB = new StringBuilder();
            ShowStructure(RootNode, "", null, stringB);
            return stringB.ToString();
        }

        //Funcion para ver la estructura del arbol
        private void ShowStructure(DialogueNode node, string indent, string optionText, StringBuilder stringB)
        {
            string prefix = optionText;
            if (optionText == null) prefix = ("");
            else prefix = $"|{optionText}|->";

            string ending;
            if (node.IsEnding) ending = $"Final, has obtenido{node.Points}puntos";
            else ending = "";
            stringB.AppendLine($"{indent}{prefix}{node.Text}{ending}");

            foreach (var opt in node.Options)
            {
                ShowStructure(opt.Target, indent + "    ", opt.Text, stringB);
            }
            
        }
    }
}
