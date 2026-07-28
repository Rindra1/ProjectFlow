export interface ProjectFlowDto {

    taskCode : string
    description : string 
    predecessors : string 
    duration : number
    earlyFinish : number
    lateFinish : number
    totalFloat : number
    freeFloat : number
}
