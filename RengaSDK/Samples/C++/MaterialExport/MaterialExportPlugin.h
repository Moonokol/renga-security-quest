/*  Sample 3: Material Export
 *
 *  This sample illustrates how to export 3D object material via the Renga API.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class MaterialExportPlugin: public Renga::IPlugin
{
public:
  MaterialExportPlugin();
  ~MaterialExportPlugin();

  bool initialize(const wchar_t* pluginDir);
  void stop();

private:
  std::unique_ptr<Renga::ActionEventSource> m_pExportMaterialsButtonClickEventSource;
};

EXPORT_PLUGIN(MaterialExportPlugin);