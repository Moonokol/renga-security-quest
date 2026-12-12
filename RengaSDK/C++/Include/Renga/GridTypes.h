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
  namespace GridTypes
  {
    /** \addtogroup Constants Constants
    *  @{
    */

    /** \addtogroup GridTypes Grid types
    *  @{
    */

    namespace Wall
    {

      /** \addtogroup WallGridTypes Wall grid types
      *  @{
      */

      /*! \page WallGridTypesPage Possible grid types for a Wall mesh
      ![](WallParts.png)
      */
      const int Undefined = 0; ///< Undefined
      const int FrontSide = 1; ///< Front face of a wall
      const int BackSide = 2; ///< Back face of a wall
      const int Bottom = 3; ///< Bottom face of a wall
      const int Top = 4; ///< Top face of a wall
      const int FirstButt = 5; ///< A face on the left side (when looking at the front face)
      const int SecondButt = 6; ///< A face on the right side (when looking at the front face)
      const int Reveal = 7; ///< Faces appearing as a result of insertion of an aperture
      const int Cut = 8; ///< Faces appearing as a result of cutting a wall by other objects

      /** @}*/
    }

    namespace Column
    {
      /** \addtogroup ColumnGridTypes Column grid types
      *  @{
      */

      /*! \page ColumnGridTypesPage Possible grid types for a Column mesh
      ![](ColumnParts.png)
      */
      const int Undefined = 0; ///< Undefined
      const int Side = 1; ///< Side faces of a column
      const int Bottom = 2; ///< Bottom face of a column
      const int Top = 3; ///< Top face of a column
      const int Cut = 4; ///< Faces appearing as a result of cutting a column by other objects

      /** @}*/
    };

    namespace Beam
    {
      /** \addtogroup BeamGridTypes Beam grid types
      *  @{
      */

      /*! \page BeamGridTypesPage Possible grid types for a Beam mesh
      ![](BeamParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Side = 1; ///< Side faces of a beam
      const int FirstButt = 2; ///< The butt where the beam building has been started
      const int SecondButt = 3; ///< The butt where the beam building has been finished
      const int Cut = 4; ///< Faces appearing as a result of cutting a beam by other objects

      /** @}*/
    };

    namespace Floor
    {
      /** \addtogroup FloorGridTypes Floor grid types
      *  @{
      */

      /*! \page FloorGridTypesPage Possible grid types for a Floor mesh
      ![](FloorParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Side = 1; ///< Side faces of a floor
      const int Bottom = 2; ///< Bottom face of a floor
      const int Top = 3; ///< Top face of a floor
      const int OpeningSide = 4; ///< Side faces appearing as a result of insertion of an aperture
      const int OpeningBottom = 5; ///< Bottom face appearing as a result of insertion of an aperture
      const int OpeningTop = 6; ///< Top face appearing as a result of insertion of an aperture
      const int Cut = 7; ///< Faces appearing as a result of cutting a floor by other objects
      
      /** @}*/
    };

    namespace Roof
    {
      /** \addtogroup FoofGridTypes Roof grid types
      *  @{
      */

      /*! \page RoofGridTypesPage Possible grid types for a Roof mesh
      ![](RoofParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Side = 1; ///< Side faces of a roof
      const int Bottom = 2; ///< Bottom faces of a roof
      const int Top = 3; ///< Top faces of a roof
      const int OpeningSide = 4; ///< Side faces appearing as a result of insertion of an aperture
      const int OpeningBottom = 5; ///< Bottom face appearing as a result of insertion of an aperture
      const int OpeningTop = 6; ///< Top face appearing as a result of insertion of an aperture
      const int Cut = 7; ///< Faces appearing as a result of cutting a roof by other objects
         
      /** @}*/
    };

    namespace Ramp
    {
      /** \addtogroup RampGridTypes Ramp grid types
      *  @{
      */

      /*! \page RampGridTypesPage Possible grid types for a Ramp mesh
      ![](RampParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Top = 1; ///< Top face of a ramp
      const int Bottom = 2; ///< Bottom face of a ramp
      const int FrontSide = 3; ///< Side face of a ramp at the end where the ramp building has been started
      const int BackSide = 4; ///< Side face of a ramp at the end where the ramp building has been finished
      const int LeftSide = 5; ///< Left side face of a ramp (when looking at the front face)
      const int RightSide = 6; ///< Right side face of a ramp (when looking at the front face)
      const int Cut = 7; ///< Faces appearing as a result of cutting a ramp by other objects
              
      /** @}*/
    };

    namespace Stairway
    {
      /** \addtogroup StairwayGridTypes Stairway grid types
      *  @{
      */

      /*! \page StairwayGridTypesPage Possible grid types for a Stairway mesh
      ![](StairwayParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Top = 1; ///< Top faces of a stairway
      const int Bottom = 2; ///< Bottom faces of a stairway
      const int LeftSide = 3; ///< Left side faces of a stairway (when looking at the starting point towards the end point)
      const int RightSide = 4; ///< Right side face of a stairway (when looking at the starting point towards the end point)
      const int Cut = 5; ///< Faces appearing as a result of cutting a stairway by other objects

      /** @}*/
    };

    namespace Window
    {
      /** \addtogroup WindowGridTypes Window grid types
      *  @{
      */

      /*! \page WindowGridTypesPage Possible grid types for a Window mesh
      ![](WindowParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Frame = 1; ///< Faces of a frame
      const int Glass = 2; ///< Faces of a glass pane
      const int Sill = 3; ///< Faces of a sill
      const int OutwardSill = 4; ///< Faces of an outward sill
      const int Reveal = 5; ///< Faces of a wall appearing as a result of a window insertion

      /** @}*/
    };

    namespace Door
    {
      /** \addtogroup DoorGridTypes Door grid types
      *  @{
      */

      /*! \page DoorGridTypesPage Possible grid types for a Door mesh
      ![](DoorParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Frame = 1; ///< Faces of a frame for fillers with glass
      const int Solid = 2; ///< Faces of solid fillers
      const int Glass = 3; ///< Faces of a glass pane
      const int Reveal = 4; ///< Faces of a wall appearing as a result of a window insertion
      const int DoorLining = 5; ///< Faces of a door lining
      const int Threshold = 6; ///< Faces of a door threshold
      const int Platband = 7; ///< Faces of a door platband

      /** @}*/
    };

    namespace Railing
    {
      /** \addtogroup RailingGridTypes Railing grid types
      *  @{
      */

      /*! \page RailingGridTypesPage Possible grid types for a Railing mesh
      ![](RailingParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Handrail = 1; ///< Faces of a handrail
      const int Filling = 2; ///< Faces of fillings
      const int Baluster = 3; ///< Faces of balusters
      const int Cut = 4; ///< Faces appearing as a result of cutting a railing by other objects

      /** @}*/
    };

    namespace SingleFooting
    {
      /** \addtogroup SingleFootingGridTypes SingleFooting grid types
      *  @{
      */

      /*! \page SingleFootingGridTypesPage Possible grid types for a SingleFooting mesh
      ![](SingleFootingParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Side = 1; ///< Side faces of a single footing
      const int Bottom = 2; ///< Bottom face of a single footing
      const int Top = 3; ///< Top face of a single footing
      const int Cut = 4; ///< Faces appearing as a result of cutting a single footing by other objects

      /** @}*/
    };

    namespace WallFooting
    {
      /** \addtogroup WallFootingGridTypes WallFooting grid types
      *  @{
      */

      /*! \page WallFootingGridTypesPage Possible grid types for a WallFooting mesh
      ![](WallFootingParts.png)
      */

      const int Undefined = 0; ///< Undefined
      const int Any = 1; ///< Any face of a wall footing

      /** @}*/
    };

    namespace Rebar
    {
      /** \addtogroup RebarGridTypes Rebar grid types
      *  @{
      */
      
      const int Undefined = 0; ///< Undefined
      const int Any = 1; ///< Any face of a rebar

      /** @}*/
    };

    namespace Room
    {
      /** \addtogroup RoomGridTypes Room grid types
      *  @{
      */

      const int Undefined = 0; ///< Undefined grid
      const int Floor = 1; ///< The face considered as room floor
      const int Ceiling = 2; ///< The face considered as room ceiling
      const int Wall = 3; ///< The face considered as room wall face (side surface)
      /** @}*/
    };

    namespace Pipe
    {
      /** \addtogroup PipeGridTypes Pipe grid types
      *  @{
      */

      const int Undefined = 0; ///< Undefined
      const int Any = 1; ///< Any face of a pipe

      /** @}*/
    };

    namespace Plate
    {
      /** \addtogroup PlateGridTypes Plate grid types
      *  @{
      */
      static const unsigned int Undefined = 0; ///< Undefined
      static const unsigned int Any = 1; ///< Any face of a plate
      /** @}*/
    };
  }
}
