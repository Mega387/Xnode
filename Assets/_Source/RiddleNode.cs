using UnityEngine;
using XNode;

namespace _Source
{
    public class RiddleNode : Node
    {
        [Input] public int entry;

        [TextArea(2, 4)]
        public string questionText;

        [Header("Варианты ответа")]
        public string leftAnswerText;
        public string rightAnswerText;
        public bool isLeftCorrect;  // true = левая кнопка правильная

        [Output] public int next;

        public override object GetValue(NodePort port)
        {
            return null;
        }

        public RiddleNode GetNextNode()
        {
            NodePort port = GetOutputPort("next");
            if (port != null && port.IsConnected)
            {
                return port.Connection.node as RiddleNode;
            }
            return null;
        }
    }
}