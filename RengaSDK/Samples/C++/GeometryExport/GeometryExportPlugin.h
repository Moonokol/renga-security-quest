/*  Sample: Geometry Export
 *
 *  This sample illustrates how to export object geometry via the Renga API.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class GeometryExportPlugin: public Renga::IPlugin
{
public:
  GeometryExportPlugin();
  ~GeometryExportPlugin();

  bool initialize(const wchar_t* pluginDir);
  void stop();

private:
  std::unique_ptr<Renga::ActionEventSource> m_pExport3DObjectsButtonClickEventSource; 
  std::unique_ptr<Renga::ActionEventSource> m_pExportGridsButtonClickEventSource;
};

EXPORT_PLUGIN(GeometryExportPlugin);