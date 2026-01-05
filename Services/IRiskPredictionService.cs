using Blaga_Alexia_Lab5.Models;
using System.Threading.Tasks;
namespace Blaga_Alexia_Lab5.Services
{
    public interface IRiskPredictionService
    {
        Task<string> PredictRiskAsync(RiskInput input);
    }
}

