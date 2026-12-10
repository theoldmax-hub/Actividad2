
using System;
using System.Collections.Generic;
using System.Drawing;

namespace Actividad2.Logic
{
    public class ItemABB
    {
        private class Node
        {
            public Item Data;
            public Node Left = null;
            public Node Right = null;

            public Node(Item data)
            {
                Data = data;
            }

 
        }
        private Node Root;

        public bool IsEmpty => Root == null;

        public int Count { get; private set;  }

        public bool Insert (Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            bool inserted = false; 
            
            Root = Insert(Root, item, ref inserted);

            if (inserted) Count++;

            return inserted;
        }       

        private Node Insert(Node node, Item item, ref bool inserted)
        {
                //Si encontramos hueco con el nodo vacio
                if (node == null)
                {
                    inserted = true;
                    return new Node(item);
                }
                //Si id es menor colocamos a la izquierda
                if (item.Id < node.Data.Id)
                {
                    node.Left = Insert(node.Left, item, ref inserted);

                }
                //si es mayor colocaremos a la derecha
                else if(item.Id > node.Data.Id)
                {
                    node.Right = Insert(node.Right, item, ref inserted);
                }
                //Si item.Id == node.Data.Id seria un duplicado, y en este caso no se anade
                

                return node;


        }
        //Buscamos un item por su id
        public Item Search(int id)
        {
            Node current = Root;

            while(current != null)
            {
                if (id == current.Data.Id) return current.Data;
                if (id < current.Data.Id)  current = current.Left;
                if (id > current.Data.Id) current = current.Right;
            }
            //Si no encontramos id que corresponde
            return null;

        }

        public List<Item> InOrder()
        {
            var result = new List<Item>();
            InOrder(Root, result);
            return result;
        }

        private void InOrder(Node node, List<Item> result)
        {
            if (node == null) return;
            InOrder(node.Left, result);
            result.Add(node.Data);
            InOrder(node.Right, result);

        }
    }
}
