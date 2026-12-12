/*  Sample: Object properties
*
*  This sample illustrates how to work with beam params via Renga API.
*
*  Copyright Renga Software LLC, 2018. All rights reserved.
*/

#pragma once

#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class BeamParamsPlugin : public Renga::IPlugin
{
public:
  BeamParamsPlugin();
  ~BeamParamsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ActionEventSource> m_pButtonClickEventSource;
};

EXPORT_PLUGIN(BeamParamsPlugin);