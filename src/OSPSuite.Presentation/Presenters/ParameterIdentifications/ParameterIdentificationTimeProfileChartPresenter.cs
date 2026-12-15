using System.Collections.Generic;
using System.Linq;
using OSPSuite.Assets;
using OSPSuite.Utility.Extensions;
using OSPSuite.Core.Chart;
using OSPSuite.Core.Chart.ParameterIdentifications;
using OSPSuite.Core.Domain;
using OSPSuite.Core.Domain.Data;
using OSPSuite.Core.Domain.ParameterIdentifications;
using OSPSuite.Core.Extensions;
using OSPSuite.Core.Services;
using OSPSuite.Presentation.Services.Charts;
using OSPSuite.Presentation.Views.ParameterIdentifications;

namespace OSPSuite.Presentation.Presenters.ParameterIdentifications
{
   public interface IParameterIdentificationTimeProfileChartPresenter : IParameterIdentificationAnalysisPresenter
   {
   }

   public class ParameterIdentificationTimeProfileChartPresenter : ParameterIdentificationAnalysisChartPresenter<ParameterIdentificationTimeProfileChart, IParameterIdentificationMultipleRunsAnalysisView, IParameterIdentificationAnalysisPresenter>, IParameterIdentificationTimeProfileChartPresenter
   {
      private readonly IDisplayUnitRetriever _displayUnitRetriever;

      public ParameterIdentificationTimeProfileChartPresenter(IParameterIdentificationMultipleRunsAnalysisView view, ChartPresenterContext chartPresenterContext, IDisplayUnitRetriever displayUnitRetriever) :
         base(view, chartPresenterContext, ApplicationIcons.TimeProfileAnalysis, PresenterConstants.PresenterKeys.ParameterIdentificationTimeProfileChartPresenter)
      {
         _displayUnitRetriever = displayUnitRetriever;
     }

      protected override void UpdateAnalysisBasedOn(IReadOnlyList<ParameterIdentificationRunResult> parameterIdentificationResults)
      {
         AddUsedObservedDataToChart();
         if (_parameterIdentification.IsRandomizedStartValueRunMode())
         {
            var bestResult = parameterIdentificationResults.MinimumBy(x => x.TotalError);
            parameterIdentificationResults.OrderBy(x => x.Index).Each(result => addSimulationOutputsForRunResult(result, curveVisible: result == bestResult));
         }
         else
         {
            parameterIdentificationResults.OrderBy(x => x.Index).Each(result => addSimulationOutputsForRunResult(result, curveVisible: true));
         }

         if (ChartIsBeingCreated)
            updateLegendVisibilityBasedOn(parameterIdentificationResults.Count);

         UpdateChartFromTemplate();
      }

      private void updateLegendVisibilityBasedOn(int numberOfRuns)
      {
         Chart.ChartSettings.LegendPosition = numberOfRuns > Constants.NUMBER_OF_RUNS_WITH_VISIBLE_LEGEND ? LegendPositions.None : LegendPositions.RightInside;
      }

      private void addSimulationOutputsForRunResult(ParameterIdentificationRunResult runResult, bool curveVisible)
      {
         addSimulationResult(runResult.BestResult.SimulationResults, runResult, curveVisible);
      }

      private void addSimulationResult(IReadOnlyList<DataRepository> simulationResults, ParameterIdentificationRunResult runResult, bool curveVisible)
      {
         AddDataRepositoriesToEditor(simulationResults);
         simulationResults.Each(simulationResult => addCurvesFor(runResult, curveVisible, simulationResult));
      }

      private void addCurvesFor(ParameterIdentificationRunResult runResult, bool curveVisible, DataRepository simulationResult)
      {
         AddCurvesFor(simulationResult, (column, curve) =>
         {
            UpdateColorForCalculationColumn(curve, column);
            curve.Visible = curveVisible;
            updateRunInformation(curve, runResult);
            adjustAxes(column);
         });
      }

      protected override void UpdateChartFromTemplate()
      {
         if (_chartTemplate == null)
            return;

         base.UpdateChartFromTemplate();

         //Curves are recreated from the template: their description is lost and their name does not identify the run anymore
         _parameterIdentification.Results.Each(updateRunInformationInCurvesOf);
      }

      private void updateRunInformationInCurvesOf(ParameterIdentificationRunResult runResult)
      {
         var allColumns = runResult.BestResult.SimulationResults.SelectMany(x => x.AllButBaseGrid()).ToList();
         Chart.Curves.Where(curve => allColumns.Contains(curve.yData)).Each(curve => updateRunInformation(curve, runResult));
      }

      private void updateRunInformation(Curve curve, ParameterIdentificationRunResult runResult)
      {
         var curveName = NameForColumn(curve.yData);
         curve.Description = CurveDescription(curveName, runResult);

         if (_isMultipleRun)
            curve.Name = $"{runResult.Index}-{curveName}";
      }

      private void adjustAxes(DataColumn calculatedColumn)
      {
         Chart.YAxis.UnitName = _displayUnitRetriever.PreferredUnitFor(calculatedColumn).Name;
      }
   }
}