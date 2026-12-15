using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using FakeItEasy;
using OSPSuite.Assets;
using OSPSuite.BDDHelper;
using OSPSuite.BDDHelper.Extensions;
using OSPSuite.Core.Chart;
using OSPSuite.Core.Chart.Mappers;
using OSPSuite.Core.Chart.ParameterIdentifications;
using OSPSuite.Core.Domain;
using OSPSuite.Core.Domain.Data;
using OSPSuite.Core.Domain.Mappers;
using OSPSuite.Core.Domain.ParameterIdentifications;
using OSPSuite.Core.Domain.Services;
using OSPSuite.Core.Domain.UnitSystem;
using OSPSuite.Core.Services;
using OSPSuite.Helpers;
using OSPSuite.Presentation.Presenters.Charts;
using OSPSuite.Presentation.Presenters.ParameterIdentifications;
using OSPSuite.Presentation.Services;
using OSPSuite.Presentation.Services.Charts;
using OSPSuite.Presentation.Views.ParameterIdentifications;
using OSPSuite.Utility.Extensions;

namespace OSPSuite.Presentation.Presentation
{
   public abstract class concern_for_ParameterIdentificationTimeProfileChartPresenter : ContextSpecification<IParameterIdentificationTimeProfileChartPresenter>
   {
      protected IPresentationSettingsTask _presentationSettingsTask;
      protected IParameterIdentificationMultipleRunsAnalysisView _view;
      protected IChartEditorAndDisplayPresenter _chartEditorAndDisplayPresenter;
      protected IDataColumnToPathElementsMapper _pathElementsMapper;
      protected IChartTemplatingTask _chartTemplatingTask;
      protected ParameterIdentificationTimeProfileChart _timeProfileAnalysis;
      protected ParameterIdentification _parameterIdentification;
      protected ParameterIdentificationRunResult _parameterIdentificationRunResult;
      protected DataRepository _observedData1;
      protected DataRepository _observedData2;
      protected OptimizationRunResult _optimizationRunResult;
      protected OutputMapping _outputMapping1;
      protected OutputMapping _outputMapping2;
      private IDimensionFactory _dimensionFactory;
      private IDisplayUnitRetriever _displayUnitRetriever;
      protected OptimizationRunResult _optimizationRunResult2;
      private IChartEditorLayoutTask _chartEditorLayoutTask;
      protected IProjectRetriever _projectRetreiver;
      private ChartPresenterContext _chartPresenterContext;
      protected ICurveNamer _curveNamer;

      protected override void Context()
      {
         _presentationSettingsTask = A.Fake<IPresentationSettingsTask>();
         _view = A.Fake<IParameterIdentificationMultipleRunsAnalysisView>();
         _chartEditorAndDisplayPresenter = A.Fake<IChartEditorAndDisplayPresenter>();
         ChartEditorPresenter = A.Fake<IChartEditorPresenter>();
         A.CallTo(() => _chartEditorAndDisplayPresenter.EditorPresenter).Returns(ChartEditorPresenter);
         _curveNamer = A.Fake<ICurveNamer>();
         _pathElementsMapper = A.Fake<IDataColumnToPathElementsMapper>();
         _chartTemplatingTask = A.Fake<IChartTemplatingTask>();
         _dimensionFactory = A.Fake<IDimensionFactory>();
         _displayUnitRetriever = A.Fake<IDisplayUnitRetriever>();
         _chartEditorLayoutTask = A.Fake<IChartEditorLayoutTask>();
         _projectRetreiver = A.Fake<IProjectRetriever>();


         _chartPresenterContext = A.Fake<ChartPresenterContext>();
         A.CallTo(() => _chartPresenterContext.EditorAndDisplayPresenter).Returns(_chartEditorAndDisplayPresenter);
         A.CallTo(() => _chartPresenterContext.CurveNamer).Returns(_curveNamer);
         A.CallTo(() => _chartPresenterContext.DataColumnToPathElementsMapper).Returns(_pathElementsMapper);
         A.CallTo(() => _chartPresenterContext.TemplatingTask).Returns(_chartTemplatingTask);
         A.CallTo(() => _chartPresenterContext.PresenterSettingsTask).Returns(_presentationSettingsTask);
         A.CallTo(() => _chartPresenterContext.DimensionFactory).Returns(_dimensionFactory);
         A.CallTo(() => _chartPresenterContext.EditorLayoutTask).Returns(_chartEditorLayoutTask);
         A.CallTo(() => _chartPresenterContext.ProjectRetriever).Returns(_projectRetreiver);


         sut = new ParameterIdentificationTimeProfileChartPresenter(_view, _chartPresenterContext, _displayUnitRetriever);

         _timeProfileAnalysis = new ParameterIdentificationTimeProfileChart();
         _outputMapping1 = A.Fake<OutputMapping>();
         _outputMapping2 = A.Fake<OutputMapping>();
         _observedData1 = DomainHelperForSpecs.ObservedData();
         _observedData2 = DomainHelperForSpecs.ObservedData();
         A.CallTo(() => _outputMapping1.WeightedObservedData).Returns(new WeightedObservedData(_observedData1));
         A.CallTo(() => _outputMapping2.WeightedObservedData).Returns(new WeightedObservedData(_observedData2));
         _parameterIdentification = new ParameterIdentification();
         _parameterIdentification.AddOutputMapping(_outputMapping1);
         _parameterIdentification.AddOutputMapping(_outputMapping2);

         _parameterIdentificationRunResult = A.Fake<ParameterIdentificationRunResult>();
         _parameterIdentification.AddResult(_parameterIdentificationRunResult);

         _optimizationRunResult = new OptimizationRunResult();
         _parameterIdentificationRunResult.BestResult = _optimizationRunResult;

         _parameterIdentificationRunResult = A.Fake<ParameterIdentificationRunResult>();
         _parameterIdentification.AddResult(_parameterIdentificationRunResult);
         _optimizationRunResult2 = new OptimizationRunResult();
         _parameterIdentificationRunResult.BestResult = _optimizationRunResult2;
      }

      protected IChartEditorPresenter ChartEditorPresenter { get; private set; }
   }

   public class When_displaying_the_results_of_a_given_parameter_identification_as_time_profile : concern_for_ParameterIdentificationTimeProfileChartPresenter
   {
      private DataRepository _simulationResult1;
      private DataColumn _outputColumn1;
      private DataColumn _firstObservedData1;
      private DataRepository _simulationResult2;
      private DataColumn _firstObservedData2;
      private List<DataRepository> _allAddedDataRepositories;

      protected override void Context()
      {
         base.Context();
         _firstObservedData1 = _observedData1.ObservationColumns().First();
         _firstObservedData2 = _observedData2.ObservationColumns().First();

         _simulationResult1 = DomainHelperForSpecs.IndividualSimulationDataRepositoryFor("SimulationResult1");
         _simulationResult2 = DomainHelperForSpecs.IndividualSimulationDataRepositoryFor("SimulationResult2");
         _outputColumn1 = _simulationResult1.AllButBaseGrid().First();

         A.CallTo(() => _outputMapping1.FullOutputPath).Returns(_outputColumn1.QuantityInfo.PathAsString);
         A.CallTo(() => _outputMapping2.FullOutputPath).Returns(_outputColumn1.QuantityInfo.PathAsString);
         _optimizationRunResult.AddResult(_simulationResult1);
         _optimizationRunResult.AddResult(_simulationResult2);
         _optimizationRunResult2.AddResult(DomainHelperForSpecs.IndividualSimulationDataRepositoryFor("SimulationResult3"));
         _optimizationRunResult2.AddResult(DomainHelperForSpecs.IndividualSimulationDataRepositoryFor("SimulationResult4"));

         _parameterIdentification.Configuration.RunMode = new MultipleParameterIdentificationRunMode();

         _allAddedDataRepositories = new List<DataRepository>();
         A.CallTo(() => ChartEditorPresenter.AddDataRepositories(A<IEnumerable<DataRepository>>._))
            .Invokes(x => _allAddedDataRepositories.AddRange(x.GetArgument<IEnumerable<DataRepository>>(0)));
      }

      protected override void Because()
      {
         sut.InitializeAnalysis(_timeProfileAnalysis, _parameterIdentification);
      }

      [Observation]
      public void only_best_result_should_be_shown_by_default()
      {
         _timeProfileAnalysis.Curves.Count(curve => curve.Visible).ShouldBeEqualTo(4);
         _timeProfileAnalysis.Curves.Count(curve => !curve.Visible).ShouldBeEqualTo(2);
      }

      [Observation]
      public void should_add_the_observed_data_to_the_chart_editor()
      {
         _allAddedDataRepositories.ShouldContain(_observedData1);
         _allAddedDataRepositories.ShouldContain(_observedData2);
      }

      [Observation]
      public void should_add_the_simulation_results_to_the_chart_editor()
      {
         _allAddedDataRepositories.ShouldContain(_simulationResult1);
      }

      [Observation]
      public void should_add_one_curve_for_each_observed_data_mapped_in_the_optimization()
      {
         _timeProfileAnalysis.FindCurveWithSameData(_firstObservedData1.BaseGrid, _firstObservedData1).ShouldNotBeNull();
         _timeProfileAnalysis.FindCurveWithSameData(_firstObservedData2.BaseGrid, _firstObservedData2).ShouldNotBeNull();
      }

      [Observation]
      public void should_add_one_curve_for_each_output_mapped_of_the_simulation_using_a_matching_color()
      {
         var observedDataCurve1 = _timeProfileAnalysis.FindCurveWithSameData(_firstObservedData1.BaseGrid, _firstObservedData1);
         var observedDataCurve2 = _timeProfileAnalysis.FindCurveWithSameData(_firstObservedData2.BaseGrid, _firstObservedData2);
         var outputCurve = _timeProfileAnalysis.FindCurveWithSameData(_outputColumn1.BaseGrid, _outputColumn1);
         outputCurve.ShouldNotBeNull();

         outputCurve.Color.ShouldBeEqualTo(observedDataCurve1.Color);
         observedDataCurve2.Color.ShouldBeEqualTo(observedDataCurve1.Color);
      }

      [Observation]
      public void should_hide_the_observed_data_curve_from_the_legend()
      {
         var observedDataCurve = _timeProfileAnalysis.FindCurveWithSameData(_firstObservedData1.BaseGrid, _firstObservedData1);
         observedDataCurve.VisibleInLegend.ShouldBeFalse();
      }
   }

   public class When_a_second_time_profile_chart_is_initialized_for_a_parameter_identification_that_already_has_a_time_profile : concern_for_ParameterIdentificationTimeProfileChartPresenter
   {
      private static readonly Color CANONICAL_COLOR = Color.Magenta;
      private ParameterIdentificationTimeProfileChart _existingTimeProfile;
      private DataRepository _simulationResult;
      private DataColumn _outputColumn;

      protected override void Context()
      {
         base.Context();
         _simulationResult = DomainHelperForSpecs.IndividualSimulationDataRepositoryFor("SimulationResult");
         _outputColumn = _simulationResult.AllButBaseGrid().First();

         A.CallTo(() => _outputMapping1.FullOutputPath).Returns(_outputColumn.QuantityInfo.PathAsString);
         A.CallTo(() => _outputMapping2.FullOutputPath).Returns(_outputColumn.QuantityInfo.PathAsString);
         _optimizationRunResult.AddResult(_simulationResult);
         _parameterIdentification.Configuration.RunMode = new MultipleParameterIdentificationRunMode();

         _existingTimeProfile = new ParameterIdentificationTimeProfileChart();
         var existingCurve = new Curve { Name = "PreviouslyColored" };
         var dimensionFactory = A.Fake<IDimensionFactory>();
         existingCurve.SetxData(_outputColumn.BaseGrid, dimensionFactory);
         existingCurve.SetyData(_outputColumn, dimensionFactory);
         existingCurve.Color = CANONICAL_COLOR;
         _existingTimeProfile.AddCurve(existingCurve, useAxisDefault: false);

         //AddAnalysis registers both charts on the PI and sets each chart's Analysable;
         //real-world callers do this through the analysis creator before handing the chart
         //to the presenter, so the chart can resolve its peers via Analysable.Analyses
         _parameterIdentification.AddAnalysis(_existingTimeProfile);
         _parameterIdentification.AddAnalysis(_timeProfileAnalysis);
      }

      protected override void Because()
      {
         sut.InitializeAnalysis(_timeProfileAnalysis, _parameterIdentification);
      }

      [Observation]
      public void should_inherit_the_color_from_the_existing_time_profile_chart()
      {
         var outputCurve = _timeProfileAnalysis.FindCurveWithSameData(_outputColumn.BaseGrid, _outputColumn);
         outputCurve.ShouldNotBeNull();
         outputCurve.Color.ShouldBeEqualTo(CANONICAL_COLOR);
      }
   }

   public class When_initializing_a_cloned_time_profile_chart_that_already_contains_the_simulation_curves : concern_for_ParameterIdentificationTimeProfileChartPresenter
   {
      private static readonly Color CLONED_COLOR = Color.Magenta;
      private DataRepository _simulationResult;
      private DataColumn _outputColumn;
      private DataColumn _firstObservedData1;

      protected override void Context()
      {
         base.Context();
         _simulationResult = DomainHelperForSpecs.IndividualSimulationDataRepositoryFor("SimulationResult");
         _outputColumn = _simulationResult.AllButBaseGrid().First();
         _firstObservedData1 = _observedData1.ObservationColumns().First();

         A.CallTo(() => _outputMapping1.FullOutputPath).Returns(_outputColumn.QuantityInfo.PathAsString);
         A.CallTo(() => _outputMapping2.FullOutputPath).Returns(_outputColumn.QuantityInfo.PathAsString);
         _optimizationRunResult.AddResult(_simulationResult);
         _parameterIdentification.Configuration.RunMode = new MultipleParameterIdentificationRunMode();

         //a clone carries the simulation curve of the source chart with its color and style
         var clonedCurve = new Curve { Name = "Cloned" };
         var dimensionFactory = A.Fake<IDimensionFactory>();
         clonedCurve.SetxData(_outputColumn.BaseGrid, dimensionFactory);
         clonedCurve.SetyData(_outputColumn, dimensionFactory);
         clonedCurve.Color = CLONED_COLOR;
         clonedCurve.LineStyle = LineStyles.Dash;
         _timeProfileAnalysis.AddCurve(clonedCurve, useAxisDefault: false);
         _parameterIdentification.AddAnalysis(_timeProfileAnalysis);
      }

      protected override void Because()
      {
         sut.InitializeAnalysis(_timeProfileAnalysis, _parameterIdentification);
      }

      [Observation]
      public void should_keep_the_color_and_style_of_the_cloned_simulation_curve()
      {
         var outputCurve = _timeProfileAnalysis.FindCurveWithSameData(_outputColumn.BaseGrid, _outputColumn);
         outputCurve.Color.ShouldBeEqualTo(CLONED_COLOR);
         outputCurve.LineStyle.ShouldBeEqualTo(LineStyles.Dash);
      }

      [Observation]
      public void should_use_the_color_of_the_cloned_simulation_curve_for_the_observed_data()
      {
         var observedDataCurve = _timeProfileAnalysis.FindCurveWithSameData(_firstObservedData1.BaseGrid, _firstObservedData1);
         observedDataCurve.Color.ShouldBeEqualTo(CLONED_COLOR);
      }
   }

   public class When_initializing_the_time_profile_analysis_for_a_parameter_identification : concern_for_ParameterIdentificationTimeProfileChartPresenter
   {
      private IProject _project;

      protected override void Context()
      {
         base.Context();
         _project = A.Fake<IProject>();
         A.CallTo(() => _projectRetreiver.CurrentProject).Returns(_project);
      }

      protected override void Because()
      {
         sut.InitializeAnalysis(_timeProfileAnalysis, _parameterIdentification);
      }

      [Observation]
      public void should_add_the_chart_template_menu_based_on_the_chart_templates_defined_in_the_project()
      {
         A.CallTo(() => ChartEditorPresenter.AddChartTemplateMenu(_project, A<Action<CurveChartTemplate>>._)).MustHaveHappened();
      }
   }

   public abstract class concern_for_ParameterIdentificationTimeProfileChartPresenterWithMultipleRuns : concern_for_ParameterIdentificationTimeProfileChartPresenter
   {
      private readonly List<DataRepository> _allDataRepositories = new List<DataRepository>();
      protected ParameterIdentificationRunResult _runResult1;
      protected ParameterIdentificationRunResult _runResult2;

      protected override void Context()
      {
         base.Context();
         _parameterIdentification.Configuration.RunMode = new MultipleParameterIdentificationRunMode();
         _runResult1 = _parameterIdentification.Results[0];
         _runResult2 = _parameterIdentification.Results[1];
         AddSimulationResultsTo(_runResult1, runIndex: 1);
         AddSimulationResultsTo(_runResult2, runIndex: 2);

         A.CallTo(() => _curveNamer.CurveNameForColumn(A<ISimulation>._, A<DataColumn>._, A<bool>._))
            .ReturnsLazily(x => x.GetArgument<DataColumn>(1).PathAsString);

         recreateChartFromTemplateOnUpdate();
         sut.InitializeAnalysis(_timeProfileAnalysis, _parameterIdentification);
      }

      protected override void Because()
      {
         sut.UpdateAnalysisBasedOn(_parameterIdentification);
      }

      protected void AddSimulationResultsTo(ParameterIdentificationRunResult runResult, int runIndex)
      {
         runResult.Index = runIndex;
         //all simulations use the same output path and their results in one run share the same repository name
         new[] {"Simulation1", "Simulation2"}.Each(simulationName =>
         {
            var simulationResult = DomainHelperForSpecs.IndividualSimulationDataRepositoryFor(simulationName);
            simulationResult.Name = Captions.ParameterIdentification.SimulationResultsForRun(runIndex);
            runResult.BestResult.AddResult(simulationResult);
         });
      }

      private void recreateChartFromTemplateOnUpdate()
      {
         var templateMapper = new CurveChartToCurveChartTemplateMapper(A.Fake<ICloneManager>());
         var chartFromTemplateService = new ChartFromTemplateService(A.Fake<IDimensionFactory>(), A.Fake<IKeyPathMapper>(), A.Fake<IDialogCreator>(), A.Fake<ICloneManager>(), A.Fake<IChartUpdater>());

         A.CallTo(() => ChartEditorPresenter.AddDataRepositories(A<IEnumerable<DataRepository>>._))
            .Invokes(x => _allDataRepositories.AddRange(x.GetArgument<IEnumerable<DataRepository>>(0)));

         A.CallTo(() => ChartEditorPresenter.RemoveAllDataRepositories()).Invokes(x => _allDataRepositories.Clear());

         A.CallTo(() => ChartEditorPresenter.AllDataColumns).ReturnsLazily(x => _allDataRepositories.SelectMany(repository => repository.Columns).ToList());

         A.CallTo(() => _chartTemplatingTask.TemplateFrom(A<CurveChart>._, A<bool>._))
            .ReturnsLazily(x => templateMapper.MapFrom(x.GetArgument<CurveChart>(0)));

         A.CallTo(() => _chartTemplatingTask.InitializeChartFromTemplate(A<CurveChart>._, A<IEnumerable<DataColumn>>._, A<CurveChartTemplate>._, A<Func<DataColumn, string>>._, A<bool>._, A<bool>._))
            .Invokes(x => chartFromTemplateService.InitializeChartFromTemplate(
               x.GetArgument<CurveChart>(0),
               x.GetArgument<IEnumerable<DataColumn>>(1),
               x.GetArgument<CurveChartTemplate>(2),
               x.GetArgument<Func<DataColumn, string>>(3)));
      }

      protected void VerifyRunIsIdentifiedInCurvesOf(ParameterIdentificationRunResult runResult)
      {
         var allColumns = runResult.BestResult.SimulationResults.SelectMany(x => x.AllButBaseGrid()).ToList();
         allColumns.Count.ShouldBeEqualTo(2);

         allColumns.Each(column =>
         {
            var curve = _timeProfileAnalysis.FindCurveWithSameData(column.BaseGrid, column);
            curve.Name.ShouldBeEqualTo($"{runResult.Index}-{column.PathAsString}");
            curve.Description.ShouldBeEqualTo(Captions.ParameterIdentification.CreateCurveDescription(column.PathAsString, runResult.Index, runResult.Description));
         });
      }
   }

   public class When_the_results_of_a_parameter_identification_with_multiple_runs_are_updated : concern_for_ParameterIdentificationTimeProfileChartPresenterWithMultipleRuns
   {
      [Observation]
      public void should_identify_the_run_in_the_name_and_description_of_each_curve()
      {
         VerifyRunIsIdentifiedInCurvesOf(_runResult1);
         VerifyRunIsIdentifiedInCurvesOf(_runResult2);
      }
   }

   public class When_the_results_of_a_parameter_identification_are_updated_with_more_runs_than_displayed_in_the_time_profile : concern_for_ParameterIdentificationTimeProfileChartPresenterWithMultipleRuns
   {
      private ParameterIdentificationRunResult _runResult3;

      protected override void Context()
      {
         base.Context();
         _runResult3 = new ParameterIdentificationRunResult();
         AddSimulationResultsTo(_runResult3, runIndex: 3);
         _parameterIdentification.AddResult(_runResult3);
      }

      [Observation]
      public void should_identify_the_run_in_the_name_and_description_of_each_curve()
      {
         VerifyRunIsIdentifiedInCurvesOf(_runResult1);
         VerifyRunIsIdentifiedInCurvesOf(_runResult2);
         VerifyRunIsIdentifiedInCurvesOf(_runResult3);
      }
   }
}