using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace _Source
{
    public class RiddleGameManager : MonoBehaviour
    {
        [Header("Данные")]
        [SerializeField] private RiddleGraph graph;

        [Header("UI Элементы")]
        [SerializeField] private Text questionText;
        [SerializeField] private Text leftButtonText;
        [SerializeField] private Text rightButtonText;
        [SerializeField] private Text statsText;
        [SerializeField] private Button backButton;

        [Header("Финал")]
        [SerializeField] private GameObject endScreen;

        private RiddleNode _currentNode;
        private int _smartCount;   // правильные ответы
        private int _stupidCount;  // неправильные ответы

        private struct TurnState
        {
            public RiddleNode Node;
            public int SmartCount;
            public int StupidCount;
        }

        private Stack<TurnState> _history = new Stack<TurnState>();

        void Start()
        {
            _smartCount = 0;
            _stupidCount = 0;
            _currentNode = graph.startNode;
            UpdateUI();
        }

        public void OnAnswer(bool leftChosen)
        {
            _history.Push(new TurnState
            {
                Node = _currentNode,
                SmartCount = _smartCount,
                StupidCount = _stupidCount
            });

            bool isCorrect = (leftChosen == _currentNode.isLeftCorrect);

            if (isCorrect)
                _smartCount++;
            else
                _stupidCount++;

            _currentNode = _currentNode.GetNextNode();
            UpdateUI();
        }

        public void Back()
        {
            if (_history.Count > 0)
            {
                TurnState previousState = _history.Pop();
                _currentNode = previousState.Node;
                _smartCount = previousState.SmartCount;
                _stupidCount = previousState.StupidCount;
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            backButton.interactable = _history.Count > 0;
            statsText.text = $"Умный: {_smartCount}  |  Глупый: {_stupidCount}";

            if (_currentNode != null)
            {
                questionText.gameObject.SetActive(true);
                questionText.text = _currentNode.questionText;
                leftButtonText.transform.parent.gameObject.SetActive(true);
                rightButtonText.transform.parent.gameObject.SetActive(true);
                leftButtonText.text = _currentNode.leftAnswerText;
                rightButtonText.text = _currentNode.rightAnswerText;
            }
            else
            {
                // Конец игры
                questionText.gameObject.SetActive(false);
                leftButtonText.transform.parent.gameObject.SetActive(false);
                rightButtonText.transform.parent.gameObject.SetActive(false);
                endScreen.SetActive(true);
            }
        }
    }
}