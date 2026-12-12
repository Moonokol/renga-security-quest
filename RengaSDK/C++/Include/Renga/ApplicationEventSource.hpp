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
#include <string>


namespace Renga
{
  RENGA_DECLARE_SDK_CALLBACK(BeforeApplicationCloseCallback, std::function<void(IApplicationCloseEvent*)>)
  RENGA_DECLARE_SDK_CALLBACK(BeforeProjectCloseCallback, std::function<void(IProjectCloseEvent*)>)
  RENGA_DECLARE_SDK_CALLBACK(ProjectCreatedCallback, std::function<void()>)
  RENGA_DECLARE_SDK_CALLBACK(ProjectOpenedCallback, std::function<void(const std::wstring&)>)
  RENGA_DECLARE_SDK_CALLBACK(ProjectSavedCallback, std::function<void(const std::wstring&)>)
  RENGA_DECLARE_SDK_CALLBACK(ProjectClosedCallback, std::function<void()>)
  RENGA_DECLARE_SDK_CALLBACK(ActiveViewChangedCallback, std::function<void(int)>)
  RENGA_DECLARE_SDK_CALLBACK(BeforeViewCloseCallback, std::function<void(int)>)
  RENGA_DECLARE_SDK_CALLBACK(ViewClosedCallback, std::function<void(int)>)
  RENGA_DECLARE_SDK_CALLBACK(ConnectedToServerCallback, std::function<void()>)
  RENGA_DECLARE_SDK_CALLBACK(DisconnectedFromServerCallback, std::function<void()>)

  class ApplicationEventSource :
    private detail::EventSource<_IApplicationEvents>,
    private detail::CallbackHolderMixin<
        BeforeApplicationCloseCallback,
        BeforeProjectCloseCallback,
        ProjectCreatedCallback,
        ProjectOpenedCallback,
        ProjectSavedCallback,
        ProjectClosedCallback,
        ActiveViewChangedCallback,
        BeforeViewCloseCallback,
        ViewClosedCallback,
        ConnectedToServerCallback,
        DisconnectedFromServerCallback>
  {
  public:
    ApplicationEventSource(IApplication* pApplication) : EventSource(pApplication) {}

    int SubscribeBeforeApplicationClose(BeforeApplicationCloseCallback beforeApplicationCloseCallback)
    {
      return subscribe(std::move(beforeApplicationCloseCallback));
    }

    void UnsubscribeBeforeApplicationClose(int callbackId) { unsubscribe<BeforeApplicationCloseCallback>(callbackId); }

    int SubscribeBeforeProjectClose(BeforeProjectCloseCallback beforeProjectCloseCallback)
    {
      return subscribe(std::move(beforeProjectCloseCallback));
    }

    void UnsubscribeBeforeProjectClose(int callbackId) { unsubscribe<BeforeProjectCloseCallback>(callbackId); }

    int SubscribeProjectCreated(ProjectCreatedCallback projectCreatedCallback)
    {
      return subscribe(std::move(projectCreatedCallback));
    }

    void UnsubscribeProjectCreated(int callbackId) { unsubscribe<ProjectCreatedCallback>(callbackId); }

    int SubscribeProjectOpened(ProjectOpenedCallback projectOpenedCallback)
    {
      return subscribe(std::move(projectOpenedCallback));
    }

    void UnsubscribeProjectOpened(int callbackId) { unsubscribe<ProjectOpenedCallback>(callbackId); }

    int SubscribeProjectSaved(ProjectSavedCallback projectSavedCallback)
    {
      return subscribe(std::move(projectSavedCallback));
    }

    void UnsubscribeProjectSaved(int callbackId) { unsubscribe<ProjectSavedCallback>(callbackId); }

    int SubscribeProjectClosed(ProjectClosedCallback projectClosedCallback)
    {
      return subscribe(std::move(projectClosedCallback));
    }

    void UnsubscribeProjectClosed(int callbackId) { unsubscribe<ProjectClosedCallback>(callbackId); }

    int SubscribeActiveViewChanged(ActiveViewChangedCallback activeViewChangedCallback)
    {
      return subscribe(std::move(activeViewChangedCallback));
    }

    void UnsubscribeActiveViewChanged(int callbackId) { unsubscribe<ActiveViewChangedCallback>(callbackId); }

    int SubscribeBeforeViewClose(BeforeViewCloseCallback beforeViewCloseCallback)
    {
      return subscribe(std::move(beforeViewCloseCallback));
    }

    void UnsubscribeBeforeViewClose(int callbackId) { unsubscribe<BeforeViewCloseCallback>(callbackId); }

    int SubscribeViewClosed(ViewClosedCallback viewClosedCallback) { return subscribe(std::move(viewClosedCallback)); }

    void UnsubscribeViewClosed(int callbackId) { unsubscribe<ViewClosedCallback>(callbackId); }
    
    int SubscribeConnectedToServer(ConnectedToServerCallback connectedToServerCallback)
    {
      return subscribe(std::move(connectedToServerCallback));
    }

    void UnsubscribeConnectedToServer(int callbackId) { unsubscribe<ConnectedToServerCallback>(callbackId); }

    int SubscribeDisconnectedFromServer(DisconnectedFromServerCallback disconnectedFromServerCallback)
    {
      return subscribe(std::move(disconnectedFromServerCallback));
    }

    void UnsubscribeDisconnectedFromServer(int callbackId) { unsubscribe<DisconnectedFromServerCallback>(callbackId); }

  private:
    // _IApplicationEvents
    HRESULT raw_OnBeforeApplicationClose(IApplicationCloseEvent* pEvent) override
    {
      fire<BeforeApplicationCloseCallback>(pEvent);
      return S_OK;
    }

    HRESULT raw_OnBeforeProjectClose(IProjectCloseEvent* pEvent) override
    {
      fire<BeforeProjectCloseCallback>(pEvent);
      return S_OK;
    }

    HRESULT raw_OnProjectCreated() override
    {
      fire<ProjectCreatedCallback>();
      return S_OK;
    }

    HRESULT raw_OnProjectOpened(BSTR filePath) override
    {
      fire<ProjectOpenedCallback>(filePath);
      return S_OK;
    }

    HRESULT raw_OnProjectSaved(BSTR filePath) override
    {
      fire<ProjectSavedCallback>(filePath);
      return S_OK;
    }

    HRESULT raw_OnProjectClosed() override
    {
      fire<ProjectClosedCallback>();
      return S_OK;
    }

    HRESULT raw_OnActiveViewChanged(int activatedViewId) override
    {
      fire<ActiveViewChangedCallback>(activatedViewId);
      return S_OK;
    }

    HRESULT raw_OnBeforeViewClose(int closingViewId) override
    {
      fire<BeforeViewCloseCallback>(closingViewId);
      return S_OK;
    }

    HRESULT raw_OnViewClosed(int closedViewId) override
    {
      fire<ViewClosedCallback>(closedViewId);
      return S_OK;
    }

    HRESULT raw_OnConnectedToServer() override
    {
      fire<ConnectedToServerCallback>();
      return S_OK;
    }

    HRESULT raw_OnDisconnectedFromServer() override
    {
      fire<DisconnectedFromServerCallback>();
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
      case 1: // id of OnApplicationClose event
        OnBeforeApplicationClose(static_cast<IApplicationCloseEvent*>(params->rgvarg[0].punkVal));
        return S_OK;
      case 2: // id of OnProjectClose event
        OnBeforeProjectClose(static_cast<IProjectCloseEvent*>(params->rgvarg[0].punkVal));
        return S_OK;
      case 3: // id of OnProjectCreated event
        OnProjectCreated();
        return S_OK;
      case 4: // id of OnProjectOpened event
        OnProjectOpened(params->rgvarg[0].bstrVal);
        return S_OK;
      case 5: // id of OnProjectSaved event
        OnProjectSaved(params->rgvarg[0].bstrVal);
        return S_OK;
      case 6:
        OnProjectClosed();
        return S_OK;
      case 7:
        OnActiveViewChanged(params->rgvarg[0].intVal);
        return S_OK;
      case 8:
        OnBeforeViewClose(params->rgvarg[0].intVal);
        return S_OK;
      case 9:
        OnViewClosed(params->rgvarg[0].intVal);
        return S_OK;
      case 10:
        OnConnectedToServer();
        return S_OK;
      case 11:
        OnDisconnectedFromServer();
        return S_OK;
      }
      return E_NOTIMPL;
    }
  };
}