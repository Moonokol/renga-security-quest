/*  Sample: Model view events
 *
 *  This sample illustrates how to subscribe and handle model view events.
 *
 *  Copyright Renga Software LLC, 2026. All rights reserved.
 */

using Renga;


namespace ModelViewEvents
{
  public class ModelViewEventsPlugin : Renga.IPlugin
  {
    private Renga.IApplication m_app;
    private Renga.ApplicationEventSource m_appEventSource;
    private readonly Dictionary<int, Renga.ModelViewEventSource> m_modelViewEventSources = [];

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();

      m_appEventSource = new ApplicationEventSource(m_app);
      m_appEventSource.ActiveViewChanged += OnActiveViewChanged;
      m_appEventSource.BeforeViewClose += OnBeforeViewClose;

      return true;
    }

    public void Stop()
    {
      m_appEventSource.Dispose();
    }

    private void OnActiveViewChanged(int activatedViewId)
    {
      if (m_app.ActiveView is IModelView modelView)
      {
        if (ConnectHandlers(modelView))
          m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info,
            "ModelViewEventsPlugin message",
            $"Handers subscribed to view with {activatedViewId} Id");
      }
    }

    private void OnBeforeViewClose(int closingViewId)
    {
      if (m_modelViewEventSources.ContainsKey(closingViewId))
      {
        m_modelViewEventSources[closingViewId].Dispose();
        m_modelViewEventSources.Remove(closingViewId);
        m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info,
          "ModelViewEventsPlugin message",
          $"Handers unsubscribed from view with {closingViewId} Id");
      }
    }

    private bool ConnectHandlers(IModelView modelView)
    {
      if (m_modelViewEventSources.ContainsKey(modelView.Id))
        return false;

      var modelViewEventSource = new ModelViewEventSource(modelView);
      modelViewEventSource.ObjectsVisibilityChanged += OnObjectsVisibilityChanged;
      modelViewEventSource.ObjectsVisualStyleChanged += OnObjectsVisualStyleChanged;
      modelViewEventSource.ViewVisualStyleChanged += OnViewVisualStyleChanged;
      m_modelViewEventSources[modelView.Id] = modelViewEventSource;
      return true;
    }

    private void OnObjectsVisibilityChanged(Array showedObjectIds, Array hiddenObjectIds)
    {
      m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info,
        "ModelViewEventsPlugin message",
        $"Showed: {showedObjectIds.Length}\n" +
        $"Hidden: {hiddenObjectIds.Length}");
    }

    private void OnObjectsVisualStyleChanged(Array changedObjectIds, VisualStyle newVisualStyle)
    {
      m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info,
        "ModelViewEventsPlugin message",
        $"{changedObjectIds.Length} objects change visual style to {newVisualStyle}");
    }

    private void OnViewVisualStyleChanged(VisualStyle newVisualStyle)
    {
      m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info, "ModelViewEventsPlugin message", $"View visual style changed to {newVisualStyle}");
    }
  }
}