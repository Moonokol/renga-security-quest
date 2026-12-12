/*  Sample: Model Objects
 *
 *  This sample illustrates how to traverse model objects in a project and read their parameters.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class ModelObjectsPlugin: public Renga::IPlugin
{
public:
  ModelObjectsPlugin();
  ~ModelObjectsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ActionEventSource> m_pReadObjectsButtonClickEventSource;
};


EXPORT_PLUGIN(ModelObjectsPlugin);