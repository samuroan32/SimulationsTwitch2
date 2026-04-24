using UnityEngine;

namespace EvolutionSim.FoodSystem
{
    /// <summary>
    /// Маркер еды.
    /// </summary>
    public class Food : MonoBehaviour
    {
        [Min(0.1f)]
        public float energyValue = 25f;
    }
}
