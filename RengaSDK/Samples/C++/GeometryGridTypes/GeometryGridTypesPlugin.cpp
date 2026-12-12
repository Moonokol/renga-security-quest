/*  Sample: Geometry Grid Types
 *
 *  This sample illustrates how to work with export object geometry grid types via the Renga API.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */


#include "GeometryGridTypesPlugin.h"

#include <Renga/CreateApplication.hpp>
#include <Renga/EntityTypes.h>
#include <Renga/GridTypes.h>
#include <Renga/MeshTypes.h>

#include <sstream>

namespace
{
  std::wstring gatherExportDataFromGrid(Renga::IGridPtr pGrid, const GUID objectType)
  {
    std::wstring ret;
    if (::IsEqualGUID(objectType, Renga::EntityTypes::Wall))
    {
      ret += L"  Grid: type - wall ";
      switch (pGrid->GetGridType())
      {
      case Renga::GridTypes::Wall::Undefined:
        ret += L"undefined";
        break;
      case Renga::GridTypes::Wall::FrontSide:
        ret += L"front side";
        break;
      case Renga::GridTypes::Wall::BackSide:
        ret += L"back side";
        break;
      case Renga::GridTypes::Wall::Bottom:
        ret += L"bottom";
        break;
      case Renga::GridTypes::Wall::Top:
        ret += L"top";
        break;
      case Renga::GridTypes::Wall::FirstButt:
        ret += L"first butt";
        break;
      case Renga::GridTypes::Wall::SecondButt:
        ret += L"second butt";
        break;
      case Renga::GridTypes::Wall::Reveal:
        ret += L"reveal";
        break;
      case Renga::GridTypes::Wall::Cut:
        ret += L"cut";
        break;
      }
      ret += L"\n";
    }
    return ret;
  }

  std::wstring gatherExportDataFromMesh(Renga::IMeshPtr pMesh, const GUID objectType)
  {
    std::wstring ret;

    ret += L"Mesh: type - ";

    auto meshType = pMesh->GetMeshType();
    if (::IsEqualGUID(meshType, Renga::MeshTypes::Undefined))
      ret += L"undefined";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::DoorReveal))
      ret += L"door reveal";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::DoorPanel))
      ret += L"door panel";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::DoorTransom))
      ret += L"door transom";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::WindowReveal))
      ret += L"window reveal";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::WindowPanel))
      ret += L"window panel";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::WindowSill))
      ret += L"window sill";
    else if (::IsEqualGUID(meshType, Renga::MeshTypes::WindowOutwardSill))
      ret += L"window outward sill";

    ret += L"\n";

    auto gridCount = pMesh->GetGridCount();
    for (int i = 0; i < gridCount; ++i)
      ret += gatherExportDataFromGrid(pMesh->GetGrid(i), objectType);
    return ret;
  }

  std::wstring gatherExportDataFromObject(Renga::IApplicationPtr pApp, Renga::IExportedObject3DPtr pObject3D)
  {
    std::wstring ret;

    ret += L"Object: ";

    auto id                     = pObject3D->GetModelObjectId();
    auto pProject               = pApp->GetProject();
    auto pModel                 = pProject->GetModel();
    auto pModelObjectCollection = pModel->GetObjects();
    if (auto pModelObject = pModelObjectCollection->GetById(id))
    {
      ret += pModelObject->GetName();
    }
    else
    {
      ret += L"Undefined as model object";
    }
    ret += L"\n";

    auto meshCount = pObject3D->GetMeshCount();
    for (int i = 0; i < meshCount; ++i)
    {
      ret += gatherExportDataFromMesh(pObject3D->GetMesh(i), pObject3D->GetModelObjectType());
    }

    ret += L"\n";

    return ret;
  }

  std::wstring gatherExportDataFromCollection(
      Renga::IApplicationPtr pApp,
      Renga::IExportedObject3DCollectionPtr pObject3DCollection)
  {
    std::wstring ret;
    ret += L"Objects exported:\n\n";

    auto size = pObject3DCollection->GetCount();
    for (int i = 0; i < size; ++i)
      ret += gatherExportDataFromObject(pApp, pObject3DCollection->Get(i));
    return ret;
  }

  void OnTriggered(Renga::IApplicationPtr pApp)
  {
    auto pProject      = pApp->GetProject();
    auto pDataExporter = pProject->GetDataExporter();

    auto command_output = gatherExportDataFromCollection(pApp, pDataExporter->GetObjects3D());

    MessageBox(
        NULL,
        (LPCWSTR)command_output.c_str(),
        (LPCWSTR)L"Export 3D objects result output",
        MB_ICONINFORMATION | MB_OK);
  }
}


GeometryGridTypesPlugin::GeometryGridTypesPlugin()
{
  ::CoInitializeEx(nullptr, COINIT_APARTMENTTHREADED);
}

GeometryGridTypesPlugin::~GeometryGridTypesPlugin()
{
  ::CoUninitialize();
}

bool GeometryGridTypesPlugin::initialize(const wchar_t* pluginDir)
{
  auto pApplication = Renga::CreateApplication();
  if (!pApplication)
    return false;

  if (auto pUI = pApplication->GetUI())
  {
    if (auto pUIPanelExtension = pUI->CreateUIPanelExtension())
    {
      if (auto pAction = pUI->CreateAction())
      {
        pAction->PutToolTip(L"Export geometry and discover mesh and grid types");
        m_actionEventSource = std::make_unique<Renga::ActionEventSource>(pAction);
        m_actionEventSource->SubscribeTriggered([pApplication] { OnTriggered(pApplication); });
        pUIPanelExtension->AddToolButton(pAction);
      }
      pUI->AddExtensionToPrimaryPanel(pUIPanelExtension);
    }
  }
  return true;
}

void GeometryGridTypesPlugin::stop()
{
  m_actionEventSource.reset();
}
