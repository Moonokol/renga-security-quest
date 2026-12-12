/*  Sample: ApplicationVersion
 *
 *  This sample illustrates how to add custom simple tool button
 *  to Renga's main toolbar and get Renga's version.
 *
 *  Copyright Renga Software LLC, 2023. All rights reserved.
 */

#include "ApplicationVersionPlugin.h"

#include <Renga/CreateApplication.hpp>

#include <sstream>
#include <string>


void ShowVersion(Renga::ProductVersion productVersion)
{
  auto ss = std::wstringstream{};

      ss << L"Application version:"
      << productVersion.Major << L'.'
      << productVersion.Minor << L'.'
      << productVersion.Patch << L'.'
      << productVersion.BuildNumber;
    
  auto message = ss.str();
  ::MessageBox(
      nullptr,
      (LPCWSTR)message.c_str(),
      (LPCWSTR) L"ApplicationVersionPluginHeader",
      MB_ICONINFORMATION | MB_OK);
}

ApplicationVersionPlugin::ApplicationVersionPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ApplicationVersionPlugin::~ApplicationVersionPlugin()
{
  ::CoUninitialize();
}

Renga::IActionPtr ApplicationVersionPlugin::CreateAction(Renga::IUIPtr pUI, const Renga::ProductVersion& productVersion)
{
  auto pAction = pUI->CreateAction();

  m_pActionEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
  m_pActionEventSource->SubscribeTriggered([productVersion] { ShowVersion(productVersion); });

  return pAction;
}

bool ApplicationVersionPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      pUIPanelExtension->AddToolButton(CreateAction(pUI, pApplication->GetVersion()));
      pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
      pUI->AddExtensionToActionsPanel(pUIPanelExtension, Renga::ViewType::ViewType_View3D);
    }
  }
  return true;
}

void ApplicationVersionPlugin::stop()
{
  m_pActionEventSource.reset();
}
