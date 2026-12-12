/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2025. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once


namespace Renga
{
  /*!
    \brief The interface for plugin
    
    This interface must be implemented by classes which are supposed to be registered as plugins in Renga.
    Plugins are loaded and initialized on the application start. 

    Please note that for all plugins the macros \c EXPORT_PLUGIN(PluginClassName) must be defined.
    
    The simplest plugin can be defined as follows:
    \code
    #include <IPlugin.h>

    class ExamplePlugin: public Renga::IPlugin
    {
    public:
      bool initialize(const wchar_t* pluginDir){return true;};
      void stop(){};
    };

    EXPORT_PLUGIN(ExamplePlugin);
    
    \endcode
  */
  class IPlugin
  {
  public:
    /// Destroys the plugin.
    virtual ~IPlugin() = default;

    /*!
      \brief This function is called on plugin initialization.

      \param[in] pluginPath Pointer a the null-terminated plugin path string.
      It is provided to help the plugin to locate its resources.
    */
    virtual bool initialize(const wchar_t* pluginPath) = 0;

    /*!
      \brief This function is called on plugin unloading.
      
      The plugin should release all owned resources here.
    */
    virtual void stop() = 0;
  };
} // end of namespace Renga


#define EXPORT_PLUGIN(PLUGIN) \
  extern "C" __declspec(dllexport)  Renga::IPlugin* createPlugin() \
{ \
  return new PLUGIN(); \
} 