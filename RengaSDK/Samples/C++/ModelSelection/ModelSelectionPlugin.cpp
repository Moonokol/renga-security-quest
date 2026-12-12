/*  Sample: Model Objects
 *
 *  This sample illustrates how to traverse model objects in a project and read their parameters.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#include "ModelSelectionPlugin.h"

#include <sstream>
#include <vector>

#include <Renga/CreateApplication.hpp>
#include <Renga/EntityTypes.h>

#include <atlsafe.h>


namespace
{
  void UpdateShowSelectedObjectsButton(Renga::ISelectionPtr pSelection, Renga::IActionPtr pShowSelectedObjectsAction)
  {
    CComSafeArray<int> selectedObjectIds(pSelection->GetSelectedObjects());
    pShowSelectedObjectsAction->PutEnabled(selectedObjectIds.GetCount() > 0);
  }

  void ShowSelectedObjects(Renga::IApplicationPtr pApp)
  {
    auto pProject = pApp->GetProject();

    if (pProject == nullptr)
      return;

    auto pModel                 = pProject->GetModel();
    auto pModelObjectCollection = pModel->GetObjects();

    auto pSelection = pApp->GetSelection();

    CComSafeArray<int> selectedObjectIds(pSelection->GetSelectedObjects());

    std::wstringstream stringStream;
    stringStream << selectedObjectIds.GetCount() << L" selected objects:" << std::endl;

    for (int i = 0; i < (int)selectedObjectIds.GetCount(); i++)
    {
      int objectId = selectedObjectIds.GetAt(i);
      stringStream << L"Object id: " << objectId << std::endl;
    }

    std::wstring resultOutput = stringStream.str();

    MessageBox(NULL, (LPCWSTR)resultOutput.c_str(), (LPCWSTR)L"Model Selection", MB_ICONINFORMATION | MB_OK);
  }

  void SelectWalls(Renga::IApplicationPtr pApp)
  {
    auto pProject = pApp->GetProject();

    if (pProject == nullptr)
      return;

    auto pModel        = pProject->GetModel();
    auto pModelObjects = pModel->GetObjects();

    CComSafeArray<int> modelObjectIds(pModelObjects->GetIds());

    std::vector<int> wallObjectIds;

    for (int i = 0; i < (int)modelObjectIds.GetCount(); i++)
    {
      int objectId = modelObjectIds.GetAt(i);

      auto pModelObject = pModelObjects->GetById(objectId);

      if (pModelObject == nullptr)
        continue;

      if (pModelObject->GetObjectType() != Renga::EntityTypes::Wall)
        continue;

      wallObjectIds.push_back(objectId);
    }

    CComSafeArray<int> wallObjectIdsSafeArray((ULONG)wallObjectIds.size());

    for (int i = 0; i < wallObjectIds.size(); i++)
      wallObjectIdsSafeArray.SetAt(i, wallObjectIds[i]);

    auto pSelection = pApp->GetSelection();
    pSelection->SetSelectedObjects(wallObjectIdsSafeArray);
  }
}

ModelSelectionPlugin::ModelSelectionPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

ModelSelectionPlugin::~ModelSelectionPlugin()
{
  ::CoUninitialize();
}

bool ModelSelectionPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  auto pSelection = pApplication->GetSelection();
  if (!pSelection)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      if (auto pShowSelectedObjectsAction = pUI->CreateAction())
      {
        UpdateShowSelectedObjectsButton(pSelection, pShowSelectedObjectsAction);

        m_pModelSelectionChangedEventSource = std::make_unique<Renga::SelectionEventSource>(pSelection);
        m_pModelSelectionChangedEventSource->SubscribeModelSelectionChanged(
            [pSelection, pShowSelectedObjectsAction]
            { UpdateShowSelectedObjectsButton(pSelection, pShowSelectedObjectsAction); });
        pShowSelectedObjectsAction->PutToolTip(L"Show selected objects");

        m_pShowSelectedObjectsButtonClickEventSource = std::make_unique<Renga::ActionEventSource>(pShowSelectedObjectsAction);
        m_pShowSelectedObjectsButtonClickEventSource->SubscribeTriggered([pApplication]
                                                                         { ShowSelectedObjects(pApplication); });
        pUIPanelExtension->AddToolButton(pShowSelectedObjectsAction);
      }

      if (auto pSelectWallsAction = pUI->CreateAction())
      {
        pSelectWallsAction->PutToolTip(L"Select walls");
        m_pSelectWallsButtonClickEventSource = std::make_unique<Renga::ActionEventSource>(pSelectWallsAction);
        m_pSelectWallsButtonClickEventSource->SubscribeTriggered([pApplication] { SelectWalls(pApplication); });
        pUIPanelExtension->AddToolButton(pSelectWallsAction);
      }

      pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
    }
  }

  return true;
}

void ModelSelectionPlugin::stop()
{
  m_pSelectWallsButtonClickEventSource.reset();
  m_pShowSelectedObjectsButtonClickEventSource.reset();
  m_pModelSelectionChangedEventSource.reset();
}