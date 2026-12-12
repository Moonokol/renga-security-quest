/*  Sample: AssemblyInstanceCreation
 *
 *  This sample illustrates how to create a complex assembly style and apply it to an assembly instance.
 *
 *  Copyright Renga Software LLC, 2025. All rights reserved.
 */

#include "AssemblyInstanceCreationPlugin.h"

#include "AssemblyCreation.h"

#include <Renga/CreateApplication.hpp>


AssemblyInstanceCreationPlugin::AssemblyInstanceCreationPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

AssemblyInstanceCreationPlugin::~AssemblyInstanceCreationPlugin()
{
  ::CoUninitialize();
}

Renga::IActionPtr AssemblyInstanceCreationPlugin::CreateAction(Renga::IUIPtr pUI, Renga::IApplicationPtr pApplication)
{
  auto pAction = pUI->CreateAction();

  m_pActionEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
  m_pActionEventSource->SubscribeTriggered([pApplication]
   { 
    create(pApplication->Project);
   });

  return pAction;
}

bool AssemblyInstanceCreationPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      pUIPanelExtension->AddToolButton(CreateAction(pUI, pApplication));
      pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
      pUI->AddExtensionToActionsPanel(pUIPanelExtension, Renga::ViewType::ViewType_View3D);
    }
  }
  return true;
}

void AssemblyInstanceCreationPlugin::stop()
{
  m_pActionEventSource.reset();
}
