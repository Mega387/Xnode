using UnityEngine;
using XNode;

namespace _Source
{
    [CreateAssetMenu(fileName = "New Riddle Graph", menuName = "RiddleGame/Riddle Graph")]
    public class RiddleGraph : NodeGraph
    {
        public RiddleNode startNode;
    }
}