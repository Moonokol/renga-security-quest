/*  Sample: System Events
*
*  This sample illustrates how to react on system events,
*  particularly how to handle the project closure notification.
*
*  Copyright Renga Software LLC, 2018. All rights reserved.
*/

#pragma once
#import <RengaCOMAPI.tlb>

#include <Renga/IPlugin.h>
#include <Renga/ActionEventSource.hpp>

#include <memory>
#include <string>


class ObjectReinfrocementPlugin : public Renga::IPlugin
{
public:
  ObjectReinfrocementPlugin();
  ~ObjectReinfrocementPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ActionEventSource> m_pButtonClickEventSource;
};


EXPORT_PLUGIN(ObjectReinfrocementPlugin);