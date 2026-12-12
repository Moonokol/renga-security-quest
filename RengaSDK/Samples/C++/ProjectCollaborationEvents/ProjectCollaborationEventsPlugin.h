/*  Sample: Project collaboration events
 *
 *  This sample illustrates how to subscribe and handle project collaboration events.
 *
 *  Copyright Renga Software LLC, 2026. All rights reserved.
 */

#pragma once

#import <RengaCOMAPI.tlb>

#include <Renga/ApplicationEventSource.hpp>
#include <Renga/IPlugin.h>
#include <Renga/ProjectCollaborationEventSource.hpp>

#include <memory>


class ProjectCollaborationEventsPlugin : public Renga::IPlugin
{
public:
  ProjectCollaborationEventsPlugin();
  ~ProjectCollaborationEventsPlugin();

  bool initialize(const wchar_t* pluginDir) override;
  void stop() override;

private:
  void onProjectOpenedOrCreated();
  void onBeforeProjectClose();
  void onProjectPublished(Renga::PublishResult);
  void onProjectSynchronized(Renga::SynchronizeResult);

  Renga::IApplicationPtr m_pApp;

  std::unique_ptr<Renga::ApplicationEventSource> m_pAppEventSource;
  std::unique_ptr<Renga::ProjectCollaborationEventSource> m_pProjectCollaborationEventSource;
};

EXPORT_PLUGIN(ProjectCollaborationEventsPlugin);