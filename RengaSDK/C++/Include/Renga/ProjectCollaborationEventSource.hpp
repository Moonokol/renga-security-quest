/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2026. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once

#include "CallbackHolderMixin.hpp"
#include "EventSource.hpp"

#include <functional>


namespace Renga
{
  RENGA_DECLARE_SDK_CALLBACK(ProjectPublishedCallback, std::function<void(PublishResult)>)
  RENGA_DECLARE_SDK_CALLBACK(ProjectSynchronizedCallback, std::function<void(SynchronizeResult)>)

  class ProjectCollaborationEventSource :
    private detail::EventSource<_IProjectCollaborationEvents>,
    private detail::CallbackHolderMixin<ProjectPublishedCallback, ProjectSynchronizedCallback>
  {
  public:
    ProjectCollaborationEventSource(IProject* pProject) : EventSource(pProject) {}

    int SubscribeProjectPublished(ProjectPublishedCallback projectPublishedCallback)
    {
      return subscribe(std::move(projectPublishedCallback));
    }

    void UnsubscribeProjectPublished(int callbackId) { unsubscribe<ProjectPublishedCallback>(callbackId); }
    
    int SubscribeProjectSynchronized(ProjectSynchronizedCallback projectSynchronizedCallback)
    {
      return subscribe(std::move(projectSynchronizedCallback));
    }

    void UnsubscribeProjectSynchronized(int callbackId) { unsubscribe<ProjectSynchronizedCallback>(callbackId); }

  private:
    // _IModelViewEvents
    HRESULT raw_OnProjectPublished(PublishResult publishResult) override
    {
      fire<ProjectPublishedCallback>(publishResult);
      return S_OK;
    }

    HRESULT raw_OnProjectSynchronized(SynchronizeResult synchronizeResult) override
    {
      fire<ProjectSynchronizedCallback>(synchronizeResult);
      return S_OK;
    }

    // IDispatch
    STDMETHODIMP Invoke(
        DISPID id,
        REFIID,
        LCID,
        unsigned short,
        DISPPARAMS* params,
        VARIANT*,
        EXCEPINFO*,
        unsigned int*) override
    {
      switch (id)
      {
      case 1:
        OnProjectPublished(static_cast<PublishResult>(params->rgvarg[0].intVal));
        return S_OK;
      case 2:
        OnProjectSynchronized(static_cast<SynchronizeResult>(params->rgvarg[0].intVal));
        return S_OK;
      }
      return E_NOTIMPL;
    }
  };
}