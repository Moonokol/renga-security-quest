/*  Sample: System Events
 *
 *  This sample illustrates how to react on system events,
 *  particularly how to handle the project closure notification.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#include "SystemEventsPlugin.h"

#include <Renga/CreateApplication.hpp>

namespace
{
  const wchar_t* c_messageHeader = L"Example of Renga event processing";

  void OnBeforeApplicationClose(Renga::IApplicationCloseEvent* pEvent)
  {
    int msgboxID = MessageBox(
        NULL,
        L"Does your plug-in allow the application to be closed?",
        c_messageHeader,
        MB_ICONQUESTION | MB_YESNO | MB_DEFBUTTON1);

    if (msgboxID == IDNO)
      pEvent->Prevent();
  }

  void OnBeforeProjectClose(Renga::IProjectCloseEvent* pEvent)
  {
    int msgboxID = MessageBox(
        NULL,
        L"Does your plug-in allow the project to be closed?",
        c_messageHeader,
        MB_ICONQUESTION | MB_YESNO | MB_DEFBUTTON1);

    if (msgboxID == IDNO)
      pEvent->Prevent();
  }

  void OnProjectClosed()
  {
    MessageBox(NULL, L"Project closed", c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnProjectCreated()
  {
    MessageBox(NULL, L"Project created", c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnProjectOpened(const std::wstring& filePath)
  {
    auto message = std::wstring(L"Project opened from: ") + filePath;
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnProjectSaved(const std::wstring& filePath)
  {
    auto message = std::wstring(L"Project saved to: ") + filePath;
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnActiveViewChanged(int activatedViewId)
  {
    auto message = L"View with " + std::to_wstring(activatedViewId) + L" Id is activated";
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnBeforeViewClose(int closingViewId)
  {
    auto message = L"View with " + std::to_wstring(closingViewId) + L" Id is about to close";
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnViewClosed(int closedViewId)
  {
    auto message = L"View with " + std::to_wstring(closedViewId) + L" Id is closed";
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnConnectedToServer()
  {
    auto message = std::wstring{L"Application has connected to the server"};
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }

  void OnDisconnectedFromServer()
  {
    auto message = std::wstring{L"Application has disconnected from the server"};
    MessageBox(NULL, message.c_str(), c_messageHeader, MB_ICONINFORMATION | MB_OK | MB_DEFBUTTON1);
  }
}

SystemEventsPlugin::SystemEventsPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

SystemEventsPlugin::~SystemEventsPlugin()
{
  ::CoUninitialize();
}

bool SystemEventsPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  m_pEventSource = std::make_unique<Renga::ApplicationEventSource>(pApplication);
  m_pEventSource->SubscribeBeforeApplicationClose(OnBeforeApplicationClose);
  m_pEventSource->SubscribeBeforeProjectClose(OnBeforeProjectClose);
  m_pEventSource->SubscribeProjectCreated(OnProjectCreated);
  m_pEventSource->SubscribeProjectOpened(OnProjectOpened);
  m_pEventSource->SubscribeProjectSaved(OnProjectSaved);
  m_pEventSource->SubscribeProjectClosed(OnProjectClosed);
  m_pEventSource->SubscribeActiveViewChanged(OnActiveViewChanged);
  m_pEventSource->SubscribeBeforeViewClose(OnBeforeViewClose);
  m_pEventSource->SubscribeViewClosed(OnViewClosed);
  m_pEventSource->SubscribeConnectedToServer(OnConnectedToServer);
  m_pEventSource->SubscribeDisconnectedFromServer(OnDisconnectedFromServer);

  return true;
}

void SystemEventsPlugin::stop()
{
  m_pEventSource.reset();
}