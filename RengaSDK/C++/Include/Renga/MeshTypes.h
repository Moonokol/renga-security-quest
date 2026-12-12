/*
 * This file is part of Renga COM SDK.
 *
 * Copyright Renga Software LLC, 2018. All rights reserved.
 *
 * RENGA SOFTWARE LLC PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
 * RENGA SOFTWARE LLC DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
 * UNINTERRUPTED OR ERROR FREE.
 */

#pragma once

namespace Renga
{
  namespace MeshTypes
  {
    /** \addtogroup Constants Constants
    *  @{
    */

    /** \addtogroup MeshTypes Mesh types
    *  @{
    */
    
    /** \addtogroup DoorMeshTypes Door mesh types
    *  @{
    */

    /*! \page DoorMeshTypesPage Possible mesh types for a Door object
    ![](DoorMeshes.png)
    */

    /*!
    \brief Meshes of this type are reveals of a wall where a door is inserted. Only these meshes are provided for structure-less doors.
    */
    const GUID DoorReveal = { 0x05128daa, 0xa1b4, 0x4d54, { 0x90, 0x59, 0x64, 0x2e, 0x24, 0xfc, 0x2e, 0x2f } };

    /*!
    \brief Door panels
    */
    const GUID DoorPanel = { 0x79f4ace1, 0xa83f, 0x46ce, { 0xb6, 0x24, 0x71, 0x8d, 0x6a, 0x3e, 0xaf, 0x5f } };

    /*!
    \brief Door transom
    */
    const GUID DoorTransom = { 0x57575977, 0xf985, 0x4b3f, { 0xa1, 0xd3, 0xe3, 0xcd, 0x4b, 0x5e, 0xce, 0xca } };
	
    /*!
    \brief Door lining
    */
    const GUID DoorLining = { 0x76d92c66, 0x6b63, 0x47a3, { 0xbe, 0x05, 0x53, 0x5a, 0x6f, 0xe6, 0x30, 0xc3 } };

    /*!
    \brief Door threshold
    */
    const GUID DoorThreshold = { 0x386ee889, 0x38aa, 0x4016, { 0x9e, 0x62, 0x6b, 0x89, 0x3f, 0x99, 0xce, 0x43 } };

    /*!
    \brief Door platband
    */
    const GUID DoorPlatband = { 0x6375f041, 0x2f95, 0x4824, { 0xb8, 0xb5, 0x43, 0x12, 0x26, 0x26, 0xb4, 0x6c } };
    /** @}*/

    /** \addtogroup WindowMeshTypes Window mesh types
    *  @{
    */

    /*! \page WindowMeshTypesPage Possible mesh types for a Window object
    ![](WindowMeshes.png)
    */

    /*!
    \brief Meshes of this type are reveals of a wall where a window is inserted. Only these meshes are provided for structure-less windows.
    */
    const GUID WindowReveal = { 0x05f96e4b, 0x4a5f, 0x4e1b, { 0x93, 0x23, 0x2a, 0x08, 0xa3, 0x66, 0xf4, 0x69 } };
    
    /*!
    \brief Window panels
    */
    const GUID WindowPanel = { 0xb3cb92fe, 0xf59b, 0x482b, { 0xb6, 0x61, 0xbc, 0x96, 0x33, 0xb1, 0x3f, 0x2d } };
    

    /*!
    \brief Window sill
    */
    const GUID WindowSill = { 0x1745ffa5, 0x30b6, 0x4325, { 0xb6, 0xd8, 0x3b, 0x6f, 0x34, 0xae, 0x32, 0xc7 } };

    /*!
    \brief Outward window sill
    */
    const GUID WindowOutwardSill = { 0x1ee76668, 0x8895, 0x470d, { 0x84, 0x4b, 0xaa, 0x65, 0x41, 0xe4, 0x37, 0xf1 } };
    /** @}*/

    /** \addtogroup OtherMeshTypes Other mesh types
    *  @{
    */

    /*!
    \brief Undefined. This is the default value for meshes.
    */
    const GUID Undefined = { 0xa403dd93, 0x7488, 0x4d44, { 0xa8, 0xe3, 0xad, 0x9d, 0x0d, 0x47, 0x6a, 0x0c } };
    /** @}*/

    /** @}*/

    /** @}*/
  }
}
