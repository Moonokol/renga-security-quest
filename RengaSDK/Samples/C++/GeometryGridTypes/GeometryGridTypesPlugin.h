/*  Sample: Geometry Grid Types
 *
 *  This sample illustrates how to work with export object geometry grid types via the Renga API.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>


class GeometryGridTypesPlugin : public Renga::IPlugin
{
public:
  GeometryGridTypesPlugin();
  ~GeometryGridTypesPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ActionEventSource> m_actionEventSource;
};

EXPORT_PLUGIN(GeometryGridTypesPlugin);
