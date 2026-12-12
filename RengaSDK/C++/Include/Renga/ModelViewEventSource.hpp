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
  RENGA_DECLARE_SDK_CALLBACK(ObjectsVisibilityChangedCallback, std::function<void(const SAFEARRAY*, const SAFEARRAY*)>)
  RENGA_DECLARE_SDK_CALLBACK(ObjectsVisualStyleChangedCallback, std::function<void(const SAFEARRAY*, VisualStyle)>)
  RENGA_DECLARE_SDK_CALLBACK(ViewVisualStyleChangedCallback, std::function<void(VisualStyle)>)

  class ModelViewEventSource :
    private detail::EventSource<_IModelViewEvents>,
    private detail::CallbackHolderMixin<
        ObjectsVisibilityChangedCallback,
        ObjectsVisualStyleChangedCallback,
        ViewVisualStyleChangedCallback>
  {
  public:
    ModelViewEventSource(IModelView* pModelView) : EventSource(pModelView) {}

    int SubscribeObjectsVisibilityChanged(ObjectsVisibilityChangedCallback objectsVisibilityChangedCallback)
    {
      return subscribe(std::move(objectsVisibilityChangedCallback));
    }

    void UnsubscribeObjectsVisibilityChanged(int callbackId)
    {
      unsubscribe<ObjectsVisibilityChangedCallback>(callbackId);
    }

    int SubscribeObjectsVisualStyleChanged(ObjectsVisualStyleChangedCallback objectsVisualStyleChangedCallback)
    {
      return subscribe(std::move(objectsVisualStyleChangedCallback));
    }

    void UnsubscribeObjectsVisualStyleChanged(int callbackId)
    {
      unsubscribe<ObjectsVisualStyleChangedCallback>(callbackId);
    }

    int SubscribeViewVisualStyleChanged(ViewVisualStyleChangedCallback viewVisualStyleChangedCallback)
    {
      return subscribe(std::move(viewVisualStyleChangedCallback));
    }

    void UnsubscribeViewVisualStyleChanged(int callbackId) { unsubscribe<ViewVisualStyleChangedCallback>(callbackId); }

  private:
    // _IModelViewEvents
    HRESULT raw_OnObjectsVisibilityChanged(SAFEARRAY* showedObjectIds, SAFEARRAY* hiddenObjectIds) override
    {
      fire<ObjectsVisibilityChangedCallback>(showedObjectIds, hiddenObjectIds);
      return S_OK;
    }

    HRESULT raw_OnObjectsVisualStyleChanged(SAFEARRAY* changedObjectIds, VisualStyle newVisualStyle) override
    {
      fire<ObjectsVisualStyleChangedCallback>(changedObjectIds, newVisualStyle);
      return S_OK;
    }

    HRESULT raw_OnViewVisualStyleChanged(VisualStyle newVisualStyle) override
    {
      fire<ViewVisualStyleChangedCallback>(newVisualStyle);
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
      case 1: // id of OnObjectsVisibilityChanged event
        OnObjectsVisibilityChanged(params->rgvarg[1].parray, params->rgvarg[0].parray);
        return S_OK;
      case 2: // id of OnObjectsVisualStyleChanged event
        OnObjectsVisualStyleChanged(params->rgvarg[1].parray, static_cast<VisualStyle>(params->rgvarg[0].intVal));
        return S_OK;
      case 3: // id of OnViewVisualStyleChanged event
        OnViewVisualStyleChanged(static_cast<VisualStyle>(params->rgvarg[0].intVal));
        return S_OK;
      }
      return E_NOTIMPL;
    }
  };
}