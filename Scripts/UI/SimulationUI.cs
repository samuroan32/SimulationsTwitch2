using UnityEngine;
using UnityEngine.UI;

namespace EvolutionSim.UI
{
    /// <summary>
    /// Обновляет текстовую панель со статистикой симуляции.
    /// </summary>
    public class SimulationUI : MonoBehaviour
    {
        [Header("Text References")]
        [SerializeField] private Text generationText;
        [SerializeField] private Text timerText;
        [SerializeField] private Text aliveText;
        [SerializeField] private Text bestFitnessText;
        [SerializeField] private Text avgFitnessText;
        [SerializeField] private Text avgSpeedText;
        [SerializeField] private Text avgVisionText;
        [SerializeField] private Text foodCountText;

        public void SetRuntimeData(
            int generation,
            float timer,
            int aliveCount,
            float bestFitness,
            float avgFitness,
            float avgSpeed,
            float avgVision,
            int foodCount)
        {
            if (generationText != null) generationText.text = $"Generation: {generation}";
            if (timerText != null) timerText.text = $"Time: {timer:0.0}s";
            if (aliveText != null) aliveText.text = $"Alive: {aliveCount}";
            if (bestFitnessText != null) bestFitnessText.text = $"Best Fitness: {bestFitness:0.0}";
            if (avgFitnessText != null) avgFitnessText.text = $"Average Fitness: {avgFitness:0.0}";
            if (avgSpeedText != null) avgSpeedText.text = $"Average Speed: {avgSpeed:0.00}";
            if (avgVisionText != null) avgVisionText.text = $"Average Vision: {avgVision:0.00}";
            if (foodCountText != null) foodCountText.text = $"Food Count: {foodCount}";
        }
    }
}
