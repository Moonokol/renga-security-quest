/*  Sample: Model Object Quantities
 *
 *  This sample illustrates how to obtain quantities of model objects.
 *
 *  Copyright Renga Software LLC, 2018. All rights reserved.
 */

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class ModelObjectQuantitiesPlugin: public Renga::IPlugin
{
public:
  ModelObjectQuantitiesPlugin();
  ~ModelObjectQuantitiesPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ActionEventSource> m_pObtainObjectQuantitiesButtonClickEventSource;
};


EXPORT_PLUGIN(ModelObjectQuantitiesPlugin);