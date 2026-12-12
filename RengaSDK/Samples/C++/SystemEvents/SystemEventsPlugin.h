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
#include <Renga/ApplicationEventSource.hpp>

#include <memory>


class SystemEventsPlugin: public Renga::IPlugin
{
public:
  SystemEventsPlugin();
  ~SystemEventsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  std::unique_ptr<Renga::ApplicationEventSource> m_pEventSource;
};


EXPORT_PLUGIN(SystemEventsPlugin);
