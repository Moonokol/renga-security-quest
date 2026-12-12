/*  Sample: Project collaboration events
 *
 *  This sample illustrates how to subscribe and handle project collaboration events.
 *
 *  Copyright Renga Software LLC, 2026. All rights reserved.
 */

using Renga;

namespace ProjectCollaborationEvents
{
  public class ProjectCollaborationEventsPlugin : Renga.IPlugin
  {
    private Renga.IApplication m_app;
    private Renga.ApplicationEventSource m_appEventSource;
    private Renga.ProjectCollaborationEventSource m_projectCollaborationEventSource;

    public bool Initialize(string pluginFolder)
    {
      m_app = new Renga.Application();

      m_appEventSource = new ApplicationEventSource(m_app);
      m_appEventSource.ProjectOpened += (_) => OnProjectOpenedOrCreated();
      m_appEventSource.ProjectCreated += OnProjectOpenedOrCreated;
      m_appEventSource.BeforeProjectClose += OnBeforeProjectClose;

      return true;
    }

    private void OnProjectOpenedOrCreated()
    {
      m_projectCollaborationEventSource = new ProjectCollaborationEventSource(m_app.Project);
      m_projectCollaborationEventSource.ProjectPublished += OnProjectPublished;
      m_projectCollaborationEventSource.ProjectSynchronized += OnProjectSynchronized;
    }

    private void OnBeforeProjectClose(ProjectCloseEventArgs _)
    {
      m_projectCollaborationEventSource.Dispose();
    }

    public void Stop()
    {
      m_appEventSource.Dispose();
    }

    private void OnProjectPublished(PublishResult publishResult)
    {
      m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info, "ProjectCollaborationEvents", $"Project published with result {publishResult}");
    }

    private void OnProjectSynchronized(SynchronizeResult synchronizeResult)
    {
      m_app.UI.ShowMessageBox(MessageIcon.MessageIcon_Info, "ProjectCollaborationEvents", $"Project synchronized with result {synchronizeResult}");
    }
  }
}