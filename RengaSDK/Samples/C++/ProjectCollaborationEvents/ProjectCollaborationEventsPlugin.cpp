#include "ProjectCollaborationEventsPlugin.h"

#include <Renga/CreateApplication.hpp>

#include <string>


ProjectCollaborationEventsPlugin::ProjectCollaborationEventsPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ProjectCollaborationEventsPlugin::~ProjectCollaborationEventsPlugin()
{
  ::CoUninitialize();
}

bool ProjectCollaborationEventsPlugin::initialize(const wchar_t*)
{
  m_pApp = Renga::CreateApplication();

  m_pAppEventSource = std::make_unique<Renga::ApplicationEventSource>(m_pApp);
  m_pAppEventSource->SubscribeProjectOpened([this](auto _) { onProjectOpenedOrCreated(); });
  m_pAppEventSource->SubscribeProjectCreated([this] { onProjectOpenedOrCreated(); });
  m_pAppEventSource->SubscribeBeforeProjectClose([this](auto _) { onBeforeProjectClose(); });

  return true;
}

void ProjectCollaborationEventsPlugin::stop()
{
  m_pAppEventSource.reset();
}

void ProjectCollaborationEventsPlugin::onProjectOpenedOrCreated()
{
  m_pProjectCollaborationEventSource = std::make_unique<Renga::ProjectCollaborationEventSource>(m_pApp->Project);
  m_pProjectCollaborationEventSource->SubscribeProjectPublished([this](Renga::PublishResult result)
                                                                { onProjectPublished(result); });
  m_pProjectCollaborationEventSource->SubscribeProjectSynchronized([this](Renga::SynchronizeResult result)
                                                                   { onProjectSynchronized(result); });
}

void ProjectCollaborationEventsPlugin::onBeforeProjectClose()
{
  m_pProjectCollaborationEventSource.reset();
}

void ProjectCollaborationEventsPlugin::onProjectPublished(Renga::PublishResult publishResult)
{
  const auto message = L"Project published with result: " + std::to_wstring(publishResult);
  m_pApp->UI->ShowMessageBox(
      Renga::MessageIcon::MessageIcon_Info,
      L"ProjectCollaborationEvents message",
      message.c_str());
}

void ProjectCollaborationEventsPlugin::onProjectSynchronized(Renga::SynchronizeResult synchronizeResult)
{
  const auto message = L"Project synchronized with result: " + std::to_wstring(synchronizeResult);
  m_pApp->UI->ShowMessageBox(
      Renga::MessageIcon::MessageIcon_Info,
      L"ProjectCollaborationEvents message",
      message.c_str());
}